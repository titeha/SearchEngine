namespace SearchEngine.Tests;

/// <summary>
/// Проверяет, что расчёт расстояния совпадает с золотым корпусом,
/// снятым с эталонной реализации до оптимизации клавиатурной модели.
/// Корпус: случайные пары (включая мутации), раскладочные эквиваленты,
/// неизвестные символы, пустые строки; пороги full/1/2/3.
/// </summary>
public class LevenshteinGoldenEquivalenceTests
{
  private const int _expectedRowCount = 6784;

  [Fact]
  public void DistanceLevenshtein_СовпадаетСЗолотымКорпусом()
  {
    string path = Path.Combine(AppContext.BaseDirectory, "TestData", "levenshtein-golden.tsv");
    int checkedRows = 0;

    foreach (string line in File.ReadLines(path))
    {
      string[] parts = line.Split('\t');
      string source = parts[0];
      string target = parts[1];
      int expected = int.Parse(parts[3]);

      int actual = parts[2] == "full"
        ? Search<int>.Levenshtein.DistanceLevenshtein(source, target)
        : Search<int>.Levenshtein.DistanceLevenshtein(source, target, int.Parse(parts[2]));

      Assert.True(
        actual == expected,
        $"Строка {checkedRows + 1}: source='{source}', target='{target}', maxDistance={parts[2]}, ожидалось {expected}, получено {actual}.");

      checkedRows++;
    }

    Assert.Equal(_expectedRowCount, checkedRows);
  }
}
