using System.Collections.Concurrent;
using System.Xml.Linq;

using SearchEngine.Models;

using static SearchEngine.Properties.Resources;

namespace SearchEngine;

/// <summary>
/// Представляет поисковый движок для точного, нечёткого и фонетического поиска
/// по заранее подготовленному строковому индексу.
/// </summary>
/// <remarks>
/// Обычный жизненный цикл экземпляра:
/// создать объект, подготовить индекс через <c>PrepareIndexResult(...)</c>,
/// затем выполнять поиск через <c>FindResult(...)</c>.
/// <para>
/// Экземпляр не следует одновременно использовать для перестроения индекса,
/// изменения настроек поиска и выполнения поиска из разных потоков.
/// </para>
/// </remarks>
public partial class Search<T> where T : struct
{
  #region Структуры для кодов клавиш
  private static readonly SortedList<char, int> _codeKeyRus = new();
  private static readonly SortedList<char, int> _codeKeyEng = new();
  private static readonly SortedList<char, int> _keyCodesRUEN;
  private static readonly SortedList<int, List<int>> _distanceCodeKey = new();

  /// <summary>
  /// Плотная карта "символ -> компактный индекс кода клавиши" для горячего пути
  /// расчёта расстояния. Значение -1 означает неизвестный символ.
  /// </summary>
  private static readonly short[] _keyCodeIndexByChar;

  /// <summary>
  /// Предвычисленная стоимость замены между компактными индексами кодов клавиш (0/1/2).
  /// </summary>
  private static readonly byte[,] _costByCodeIndex;
  #endregion

  #region Поля
  private bool _isNumberSearch;
  private int _precision;
  private int _missprintCount;

  /// <summary>
  /// Индекс фонетических ключей-кандидатов для поиска на расстоянии одной правки.
  /// </summary>
  private Dictionary<string, List<string>>? _phoneticCandidateIndex;
  private protected SortedList<string, IndexList<T>>? _searchIndex;
  private protected SortedSet<string> _searchList;

  private bool _isIndexComplete;
  #endregion

  #region Свойства
  /// <summary>
  /// Получает значение, указывающее, включён ли фонетический поиск.
  /// </summary>
  public bool IsPhoneticSearch { get; }

  /// <summary>
  /// Получает или задаёт значение, указывающее, разрешён ли поиск по числовым данным.
  /// </summary>
  /// <remarks>
  /// Числовой поиск не используется вместе с фонетическим режимом.
  /// </remarks>
  public bool IsNumberSearch
  {
    get => _isNumberSearch;
    set
    {
      if (_isNumberSearch != value && !IsPhoneticSearch)
        _isNumberSearch = value;
    }
  }

  /// <summary>
  /// Получает или задаёт точность нечёткого поиска в процентах.
  /// </summary>
  public int PrecisionSearch
  {
    get => _precision;
    set
    {
      if (_precision != value && value >= 0 && value <= 100)
        _precision = value;
    }
  }

  /// <summary>
  /// Получает или задаёт допустимое количество опечаток для нечёткого поиска.
  /// </summary>
  public int AcceptableCountMisprint
  {
    get => _missprintCount;
    set
    {
      if (_missprintCount != value && value >= 0)
        _missprintCount = value;
    }
  }

  /// <summary>
  /// Получает или задаёт тип поискового механизма.
  /// </summary>
  public SearchType SearchType { get; set; }

  /// <summary>
  /// Получает или задаёт место поиска внутри слова.
  /// </summary>
  public SearchLocation SearchLocation { get; set; }

  /// <summary>
  /// Получает значение, указывающее, завершено ли построение индекса.
  /// </summary>
  public bool IsIndexComplete
  {
    get => _isIndexComplete;
    set
    {
      _isIndexComplete = value;
      OnCreateIndexComplete();
    }
  }
  #endregion

  #region Конструкторы
  static Search()
  {
    XDocument loadDoc = XDocument.Parse(CodeKeysRus);
    foreach (XElement item in loadDoc.Root!.Elements("key"))
      _codeKeyRus.Add(Convert.ToChar(item.Attribute("char")!.Value), int.Parse(item.Value));

    loadDoc = XDocument.Parse(CodeKeysEng);
    foreach (XElement item in loadDoc.Root!.Elements("key"))
      _codeKeyEng.Add(Convert.ToChar(item.Attribute("char")!.Value), int.Parse(item.Value));

    loadDoc = XDocument.Parse(CommonKeyCodes);
    foreach (XElement item in loadDoc.Root!.Elements("key"))
    {
      char _sym = Convert.ToChar(item.Attribute("char")!.Value);
      int _code = int.Parse(item.Value);
      _codeKeyEng.Add(_sym, _code);
      _codeKeyRus.Add(_sym, _code);
    }

    _keyCodesRUEN = _codeKeyEng.Concatenate(_codeKeyRus);

    loadDoc = XDocument.Parse(DistanceCodeKey);
    foreach (XElement item in loadDoc.Root!.Elements("key"))
    {
      int code = int.Parse(item.Attribute("id")!.Value);
      List<int> aroundKeysCode = new();
      foreach (XElement _key in item.Elements("near_key"))
        aroundKeysCode.Add(int.Parse(_key.Value));
      _distanceCodeKey.Add(code, aroundKeysCode);
    }

    // Предвычисление клавиатурной модели для горячего пути расстояния Левенштейна:
    // вместо бинарных поисков на каждую ячейку DP используются чтения из массивов.
    // Карта строится по уже объединённому _keyCodesRUEN, чтобы сохранить семантику
    // слияния раскладок для символов, встречающихся в обеих (точка, запятая и т.п.).
    int maxChar = 0;
    foreach (char symbol in _keyCodesRUEN.Keys)
      if (symbol > maxChar)
        maxChar = symbol;

    int[] codes = _keyCodesRUEN.Values.Distinct().OrderBy(code => code).ToArray();
    Dictionary<int, int> codeIndexes = new(codes.Length);
    for (int i = 0; i < codes.Length; i++)
      codeIndexes.Add(codes[i], i);

    _keyCodeIndexByChar = new short[maxChar + 1];
    Array.Fill(_keyCodeIndexByChar, (short)-1);
    foreach ((char symbol, int code) in _keyCodesRUEN)
      _keyCodeIndexByChar[symbol] = (short)codeIndexes[code];

    _costByCodeIndex = new byte[codes.Length, codes.Length];
    for (int i = 0; i < codes.Length; i++)
    {
      for (int j = 0; j < codes.Length; j++)
      {
        int sourceCode = codes[i];
        int targetCode = codes[j];

        byte cost = 2;
        if (sourceCode != 0 && sourceCode == targetCode)
          cost = 0;
        else if (_distanceCodeKey.TryGetValue(sourceCode, out List<int>? nearKeys) && nearKeys.Contains(targetCode))
          cost = 1;

        _costByCodeIndex[i, j] = cost;
      }
    }
  }

  /// <summary>
  /// Создаёт экземпляр поискового движка со стандартными настройками.
  /// </summary>
  public Search()
  {
    _isNumberSearch = false;
    _precision = -1;
    _missprintCount = -1;
    _searchList = [];
    _searchIndex = [];
    _isIndexComplete = false;

    _phoneticEncoder = EncodeDefaultPhoneticKeys;
  }

  /// <summary>
  /// Создаёт экземпляр поискового движка и задаёт режим фонетического поиска.
  /// </summary>
  /// <param name="isPhoneticSearch">
  /// <see langword="true"/>, если нужно использовать фонетический поиск.
  /// </param>
  public Search(bool isPhoneticSearch) : this(isPhoneticSearch, phoneticKeyEncoder: null) { }
  #endregion

  #region Методы
  private protected void DisassemblyString(string source)
  {
    _searchList.Clear();

    foreach (string searchItem in DisassembleSearchTerms(source))
      _searchList.Add(searchItem);
  }

  private SearchResultList<T> ExactSearch(string searchValue, SearchLocation searchLocation)
  {
    SearchResultList<T> searchResult = new();
    searchResult.Items.Add(0, new IndexList<T>());
    bool origin = SearchLocation.BeginWord == searchLocation;
    int sLength = searchValue.Length;

    // Ручной скан вместо PLINQ: накладные расходы PLINQ не окупаются
    // на дешёвой поэлементной работе (замеры S9, тот же паттерн, что S8).
    IList<string> keys = _searchIndex!.Keys;
    IList<IndexList<T>> values = _searchIndex!.Values;
#if !DEBUG
    ConcurrentBag<IndexList<T>> matched = new();

    Parallel.ForEach(
      Partitioner.Create(0, keys.Count),
      new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount },
      range =>
      {
        for (int i = range.Item1; i < range.Item2; i++)
        {
          string key = keys[i];
          if (key.Length < sLength)
            continue;

          int position = key.IndexOf(searchValue, StringComparison.OrdinalIgnoreCase);
          if (position == 0 && origin || !origin && position >= 0)
            matched.Add(values[i]);
        }
      });
#else
    List<IndexList<T>> matched = new();
    for (int i = 0; i < keys.Count; i++)
    {
      string key = keys[i];
      if (key.Length < sLength)
        continue;

      int position = key.IndexOf(searchValue, StringComparison.OrdinalIgnoreCase);
      if (position == 0 && origin || !origin && position >= 0)
        matched.Add(values[i]);
    }
#endif

    searchResult.Items[0] = searchResult[0].UnionIndexes(matched);

    return searchResult;
  }

  private SearchResultList<T> FuzzySearch(string searchValue, int distance, SearchLocation searchLocation)
  {
    SearchResultList<T> searchResult = new();
    bool origin = SearchLocation.BeginWord == searchLocation;
    int sLength = searchValue.Length;

    static int CalculateResult(string searchValue, string targetString, bool origin, int maxDistance)
    {
      int targetLength = targetString.Length;
      int searchLength = searchValue.Length;

      if (searchLength > targetLength)
        return maxDistance + 1;

      ReadOnlySpan<char> searchSpan = searchValue.AsSpan();

      if (searchLength == targetLength)
        return Levenshtein.DistanceLevenshtein(searchSpan, targetString.AsSpan(), maxDistance);

      if (origin)
        return Levenshtein.DistanceLevenshtein(searchSpan, targetString.AsSpan(0, searchLength), maxDistance);

      int bestDistance = maxDistance + 1;
      int windowCount = targetLength - searchLength + 1;

      for (int i = 0; i < windowCount; i++)
      {
        int currentDistance = Levenshtein.DistanceLevenshtein(
          searchSpan,
          targetString.AsSpan(i, searchLength),
          maxDistance);

        if (currentDistance < bestDistance)
          bestDistance = currentDistance;

        if (bestDistance == 0)
          break;
      }

      return bestDistance;
    }

    if (distance == 0)
      searchResult = ExactSearch(searchValue, searchLocation);
    else
    {
      // Ручной параллельный скан с локальными корзинами дистанций вместо PLINQ:
      // PLINQ даёт большие фиксированные накладные расходы и аллокации на запрос,
      // которые не окупаются при дешёвом расчёте расстояния (замеры S8).
      IList<string> keys = _searchIndex!.Keys;
      IList<IndexList<T>> values = _searchIndex!.Values;
      Dictionary<int, IndexList<T>> buckets = new();
#if !DEBUG
      object sync = new();

      Parallel.ForEach(
        Partitioner.Create(0, keys.Count),
        new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount },
        range =>
        {
          Dictionary<int, IndexList<T>> localBuckets = new();
          for (int i = range.Item1; i < range.Item2; i++)
          {
            string key = keys[i];
            if (key.Length < sLength)
              continue;

            int currentDistance = CalculateResult(searchValue, key, origin, distance);
            if (currentDistance > distance)
              continue;

            localBuckets[currentDistance] = localBuckets.TryGetValue(currentDistance, out IndexList<T>? accumulated)
              ? UnionSortedIndexLists(values[i], accumulated)
              : values[i];
          }

          lock (sync)
          {
            foreach (KeyValuePair<int, IndexList<T>> bucket in localBuckets)
              buckets[bucket.Key] = buckets.TryGetValue(bucket.Key, out IndexList<T>? accumulated)
                ? UnionSortedIndexLists(bucket.Value, accumulated)
                : bucket.Value;
          }
        });
#else
      for (int i = 0; i < keys.Count; i++)
      {
        string key = keys[i];
        if (key.Length < sLength)
          continue;

        int currentDistance = CalculateResult(searchValue, key, origin, distance);
        if (currentDistance > distance)
          continue;

        buckets[currentDistance] = buckets.TryGetValue(currentDistance, out IndexList<T>? accumulated)
          ? UnionSortedIndexLists(values[i], accumulated)
          : values[i];
      }
#endif

      foreach (KeyValuePair<int, IndexList<T>> bucket in buckets)
        searchResult.Items.Add(bucket.Key, bucket.Value);
    }

    return searchResult;
  }

  /// <summary>
  /// Выполняет фонетический поиск по подготовленному индексу.
  /// </summary>
  /// <param name="searchValue">Фонетически нормализованное слово запроса.</param>
  /// <returns>Результат фонетического поиска.</returns>
  private SearchResultList<T> PhoneticFind(string searchValue)
  {
    SearchResultList<T> searchResult = new();

    searchResult.Items.Add(0, new IndexList<T>());

    if (_searchIndex is null || _searchIndex.Count == 0)
      return searchResult;

    int searchLength = searchValue.Length;

    List<T>? exactIndexes = null;
    List<T>? nearIndexes = null;

    foreach (string targetString in EnumeratePhoneticCandidateKeys(searchValue))
    {
      if (_searchIndex is null)
        break;

      if (!_searchIndex.TryGetValue(targetString, out IndexList<T>? indexList))
        continue;

      int distance = CalculatePhoneticDistance(
        searchValue,
        targetString);

      if (distance > 1)
        continue;

      IReadOnlyList<T> indexes = indexList.InternalItems;

      if (indexes.Count == 0)
        continue;

      if (distance == 0)
        exactIndexes = exactIndexes is null ? [.. indexes] : SortedListMerge.Union(exactIndexes, indexes);
      else
        nearIndexes = nearIndexes is null ? [.. indexes] : SortedListMerge.Union(nearIndexes, indexes);
    }

    if (exactIndexes is { Count: > 0 })
      searchResult.Items[0] = new IndexList<T>(exactIndexes, sort: false);

    if (nearIndexes is { Count: > 0 })
      searchResult.Items[1] = new IndexList<T>(nearIndexes, sort: false);

    return searchResult;

    static int CalculatePhoneticDistance(
      string searchValue,
      string targetString)
    {
      if (targetString.StartsWith(searchValue, StringComparison.Ordinal))
        return 0;

      int searchLength = searchValue.Length;

      ReadOnlySpan<char> searchSpan = searchValue.AsSpan();

      ReadOnlySpan<char> targetSpan = targetString.Length > searchLength
        ? targetString.AsSpan(0, searchLength + 1)
        : targetString.AsSpan();

      return Levenshtein.DistanceLevenshteinUpToOne(
        searchSpan,
        targetSpan);
    }
  }

  internal void IndexPreparing()
  {
    IsIndexComplete = false;

    _searchIndex?.Clear();

    _phoneticCandidateIndex?.Clear();
    _phoneticCandidateIndex = null;
  }

  private void OnCreateIndexComplete() => CreateIndexComplete?.Invoke(this, EventArgs.Empty);
  #endregion Методы

  #region События
  /// <summary>
  /// Происходит после завершения построения поискового индекса.
  /// </summary>
  public event EventHandler? CreateIndexComplete;
  #endregion
}