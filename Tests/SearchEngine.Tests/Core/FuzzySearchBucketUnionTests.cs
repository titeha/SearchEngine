using SearchEngine.Models;

namespace SearchEngine.Tests;

/// <summary>
/// Регрессия: корзина дистанции нечёткого поиска должна объединять документы
/// всех совпавших ключей, а не пересекать их. При общих префиксах (иванов /
/// иванова / ивановы) несколько ключей попадают в одну корзину, и пересечение
/// молча теряло всю выдачу, если ни один документ не содержит все слова сразу.
/// </summary>
public class FuzzySearchBucketUnionTests
{
  private static async Task<Search<int>> CreatePrefixFamilySearch()
  {
    Search<int> search = new();

    var source = new[]
    {
      new Test<int> { Id = 1, Text = "иванова" },
      new Test<int> { Id = 2, Text = "ивановы" },
      new Test<int> { Id = 3, Text = "иванов" }
    };

    await search.PrepareIndexResult(source);
    return search;
  }

  [Theory]
  [InlineData(SearchLocation.BeginWord, 1)]
  [InlineData(SearchLocation.BeginWord, 2)]
  [InlineData(SearchLocation.InWord, 1)]
  [InlineData(SearchLocation.InWord, 2)]
  public async Task FuzzySearch_КлючиСОбщимПрефиксом_ВозвращаютВсеДокументы(
    SearchLocation location,
    int acceptableCountMisprint)
  {
    Search<int> search = await CreatePrefixFamilySearch();

    SearchRequest request = new()
    {
      SearchType = SearchType.NearSearch,
      SearchLocation = location,
      MatchMode = QueryMatchMode.AllTerms,
      AcceptableCountMisprint = acceptableCountMisprint
    };

    var result = search.FindResult("иванов", request);

    Assert.True(result.IsSuccess);
    Assert.Contains(1, result.Value![0].Items);
    Assert.Contains(2, result.Value![0].Items);
    Assert.Contains(3, result.Value![0].Items);
    Assert.Equal(3, result.Value![0].Items.Count());
  }

  [Fact]
  public async Task FuzzySearch_ДокументСНесколькимиСовпавшимиСловами_НеДублируется()
  {
    Search<int> search = new();

    var source = new[]
    {
      new Test<int> { Id = 1, Text = "иванова" },
      new Test<int> { Id = 2, Text = "иванов иванова" }
    };

    await search.PrepareIndexResult(source);

    SearchRequest request = new()
    {
      SearchType = SearchType.NearSearch,
      SearchLocation = SearchLocation.BeginWord,
      MatchMode = QueryMatchMode.AllTerms,
      AcceptableCountMisprint = 1
    };

    var result = search.FindResult("иванов", request);

    Assert.True(result.IsSuccess);
    Assert.Equal(new[] { 1, 2 }, result.Value![0].Items.OrderBy(x => x));
  }

  [Fact]
  public async Task FuzzySearch_НулевойПорог_СохраняетПоведениеТочногоПоиска()
  {
    Search<int> search = await CreatePrefixFamilySearch();

    SearchRequest request = new()
    {
      SearchType = SearchType.NearSearch,
      SearchLocation = SearchLocation.BeginWord,
      MatchMode = QueryMatchMode.AllTerms,
      AcceptableCountMisprint = 0
    };

    var result = search.FindResult("иванов", request);

    Assert.True(result.IsSuccess);
    Assert.Equal(new[] { 1, 2, 3 }, result.Value![0].Items.OrderBy(x => x));
  }
}
