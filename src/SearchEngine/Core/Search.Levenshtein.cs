using StringFunctions;

using static System.Math;

namespace SearchEngine;

public partial class Search<T> where T : struct
{
  internal static class Levenshtein
  {
    private const int _maxStackAllocatedRowLength = 128;

    public static int DistanceLevenshtein(string source, string target)
    {
      if (ReferenceEquals(source, target))
        return 0;

      if (source.IsNullOrEmpty())
        return target.IsNullOrEmpty() ? 0 : target.Length * 2;

      if (target.IsNullOrEmpty())
        return source.Length * 2;

      return DistanceLevenshtein(source.AsSpan(), target.AsSpan(), int.MaxValue);
    }

    public static int DistanceLevenshtein(string source, string target, int maxDistance)
    {
      if (maxDistance < 0)
        throw new ArgumentOutOfRangeException(nameof(maxDistance), "Максимальное расстояние не может быть отрицательным.");

      if (ReferenceEquals(source, target))
        return 0;

      if (source.IsNullOrEmpty())
        return LimitByThreshold(target.IsNullOrEmpty() ? 0 : target.Length * 2, maxDistance);

      if (target.IsNullOrEmpty())
        return LimitByThreshold(source.Length * 2, maxDistance);

      return DistanceLevenshtein(source.AsSpan(), target.AsSpan(), maxDistance);
    }

    public static int DistanceLevenshtein(ReadOnlySpan<char> source, ReadOnlySpan<char> target, int maxDistance)
    {
      if (Abs(source.Length - target.Length) > maxDistance)
        return maxDistance + 1;

      if (maxDistance < 0)
        throw new ArgumentOutOfRangeException(nameof(maxDistance), "Максимальное расстояние не может быть отрицательным.");

      if (source.SequenceEqual(target))
        return 0;

      if (source.IsEmpty)
        return LimitByThreshold(target.Length * 2, maxDistance);

      if (target.IsEmpty)
        return LimitByThreshold(source.Length * 2, maxDistance);

      // Минимально возможная разница не может быть меньше разницы длин.
      // Это дешёвый отсев для ограниченного поиска.
      if (Abs(source.Length - target.Length) > maxDistance)
        return AboveThreshold(maxDistance);

      int targetLength = target.Length;
      int sourceLength = source.Length;
      int rowLength = targetLength + 1;

      // Индексы кодов клавиш target вычисляются один раз на вызов,
      // чтобы во внутреннем цикле DP остались только чтения из массивов.
      Span<short> targetCodeIndexes = targetLength <= _maxStackAllocatedRowLength ? stackalloc short[targetLength] : new short[targetLength];
      for (int j = 0; j < targetLength; j++)
        targetCodeIndexes[j] = (short)GetKeyCodeIndex(target[j]);

      Span<int> row0 = rowLength <= _maxStackAllocatedRowLength ? stackalloc int[rowLength] : new int[rowLength];
      Span<int> row1 = rowLength <= _maxStackAllocatedRowLength ? stackalloc int[rowLength] : new int[rowLength];
      Span<int> row2 = rowLength <= _maxStackAllocatedRowLength ? stackalloc int[rowLength] : new int[rowLength];

      Span<int> previousPrevious = row0;
      Span<int> previous = row1;
      Span<int> current = row2;

      for (int j = 0; j <= targetLength; j++)
        previous[j] = j * 2;

      int result = 0;

      for (int i = 1; i <= sourceLength; i++)
      {
        current[0] = i * 2;

        int minDistanceInRow = current[0];
        int compensation = i == sourceLength ? 1 : 2;

        // Коды символов source и готовность к транспозиции вычисляются один раз на строку.
        char sourceChar = source[i - 1];
        int sourceCodeIndex = GetKeyCodeIndex(sourceChar);
        int previousSourceCodeIndex = i > 1 ? GetKeyCodeIndex(source[i - 2]) : -1;
        bool canTranspose = i > 1 && sourceCodeIndex >= 0 && previousSourceCodeIndex >= 0;

        for (int j = 1; j <= targetLength; j++)
        {
          int targetCodeIndex = targetCodeIndexes[j - 1];

          int replaceCost = sourceCodeIndex >= 0 && targetCodeIndex >= 0
            ? _costByCodeIndex[sourceCodeIndex, targetCodeIndex]
            : sourceChar == target[j - 1] ? 0 : 2;

          int deleteDistance = previous[j] + compensation;
          int insertDistance = current[j - 1] + compensation;
          int replaceDistance = previous[j - 1] + replaceCost;

          int value = Min(Min(deleteDistance, insertDistance), replaceDistance);

          if (canTranspose
              && j > 1
              && sourceCodeIndex == targetCodeIndexes[j - 2]
              && previousSourceCodeIndex == targetCodeIndex)
            value = Min(value, previousPrevious[j - 2] + 2);

          current[j] = value;

          minDistanceInRow = Min(minDistanceInRow, value);
        }

        if (minDistanceInRow > maxDistance)
          return AboveThreshold(maxDistance);

        result = current[targetLength];

        Span<int> temp = previousPrevious;
        previousPrevious = previous;
        previous = current;
        current = temp;
      }

      return LimitByThreshold(result, maxDistance);
    }

    /// <summary>
    /// Быстро вычисляет расстояние Левенштейна для случая,
    /// когда интересует только порог не больше одной правки.
    /// </summary>
    /// <param name="source">Исходная строка.</param>
    /// <param name="target">Сравниваемая строка.</param>
    /// <returns>
    /// <c>0</c>, если строки эквивалентны;
    /// <c>1</c>, если расстояние не больше одной правки;
    /// <c>2</c>, если расстояние больше одной правки.
    /// </returns>
    /// <remarks>
    /// Метод предназначен для горячего пути фонетического поиска,
    /// где используется только порог <c>distance &lt;= 1</c>.
    /// Стоимость замены символов вычисляется через тот же механизм,
    /// что и в полном расчёте расстояния.
    /// </remarks>
    public static int DistanceLevenshteinUpToOne(
      ReadOnlySpan<char> source,
      ReadOnlySpan<char> target)
    {
      if (source.SequenceEqual(target))
        return 0;

      int lengthDifference = source.Length - target.Length;

      if (lengthDifference is < -1 or > 1)
        return 2;

      if (lengthDifference == 0)
        return CalculateSameLengthDistanceUpToOne(source, target);

      return source.Length < target.Length
        ? CalculateSingleInsertionDistanceUpToOne(source, target)
        : CalculateSingleInsertionDistanceUpToOne(target, source);
    }

    /// <summary>
    /// Вычисляет расстояние для строк одинаковой длины,
    /// ограниченное одной правкой.
    /// </summary>
    private static int CalculateSameLengthDistanceUpToOne(
      ReadOnlySpan<char> source,
      ReadOnlySpan<char> target)
    {
      int distance = 0;

      for (int i = 0; i < source.Length; i++)
      {
        int cost = CostDistanceSymbol(source[i], target[i]);

        if (cost == 0)
          continue;

        distance += cost;

        if (distance > 1)
          return 2;
      }

      return distance;
    }

    /// <summary>
    /// Вычисляет расстояние для строк, отличающихся по длине на один символ.
    /// </summary>
    /// <param name="shorter">Более короткая строка.</param>
    /// <param name="longer">Более длинная строка.</param>
    /// <returns>
    /// <c>1</c>, если более длинная строка отличается одной вставкой;
    /// иначе <c>2</c>.
    /// </returns>
    private static int CalculateSingleInsertionDistanceUpToOne(
      ReadOnlySpan<char> shorter,
      ReadOnlySpan<char> longer)
    {
      int shorterIndex = 0;
      int longerIndex = 0;

      bool insertionUsed = false;

      while (shorterIndex < shorter.Length && longerIndex < longer.Length)
      {
        if (CostDistanceSymbol(shorter[shorterIndex], longer[longerIndex]) == 0)
        {
          shorterIndex++;
          longerIndex++;

          continue;
        }

        if (insertionUsed)
          return 2;

        insertionUsed = true;
        longerIndex++;
      }

      return 1;
    }

    private static int CostDistanceSymbol(char source, char target)
    {
      if (source == target)
        return 0;

      int sourceIndex = GetKeyCodeIndex(source);
      int targetIndex = GetKeyCodeIndex(target);

      if (sourceIndex < 0 || targetIndex < 0)
        return 2;

      return _costByCodeIndex[sourceIndex, targetIndex];
    }

    private static int GetKeyCodeIndex(char symbol)
    {
      short[] map = _keyCodeIndexByChar;
      return (uint)symbol < (uint)map.Length ? map[symbol] : -1;
    }

    private static int LimitByThreshold(int distance, int maxDistance) => distance <= maxDistance ? distance : AboveThreshold(maxDistance);

    private static int AboveThreshold(int maxDistance) => maxDistance == int.MaxValue ? int.MaxValue : maxDistance + 1;
  }
}
