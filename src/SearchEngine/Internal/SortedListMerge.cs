namespace SearchEngine;

/// <summary>
/// Двухпроходные операции над отсортированными списками без дубликатов.
/// Общий механизм для поисковых корзин и списков индексов: без HashSet и
/// повторных сортировок, только последовательное сравнение элементов.
/// </summary>
internal static class SortedListMerge
{
  /// <summary>
  /// Строит объединение двух отсортированных списков без дублей.
  /// </summary>
  /// <param name="left">Первый список.</param>
  /// <param name="right">Второй список.</param>
  /// <returns>Отсортированный список уникальных элементов.</returns>
  public static List<T> Union<T>(IReadOnlyList<T> left, IReadOnlyList<T> right)
  {
    List<T> result = new(left.Count + right.Count);

    Comparer<T> comparer = Comparer<T>.Default;

    int leftIndex = 0;
    int rightIndex = 0;

    while (leftIndex < left.Count && rightIndex < right.Count)
    {
      T leftValue = left[leftIndex];
      T rightValue = right[rightIndex];

      int comparison = comparer.Compare(leftValue, rightValue);

      if (comparison == 0)
      {
        AddIfDifferentFromLast(result, leftValue, comparer);

        leftIndex++;
        rightIndex++;

        continue;
      }

      if (comparison < 0)
      {
        AddIfDifferentFromLast(result, leftValue, comparer);
        leftIndex++;
      }
      else
      {
        AddIfDifferentFromLast(result, rightValue, comparer);
        rightIndex++;
      }
    }

    while (leftIndex < left.Count)
    {
      AddIfDifferentFromLast(result, left[leftIndex], comparer);
      leftIndex++;
    }

    while (rightIndex < right.Count)
    {
      AddIfDifferentFromLast(result, right[rightIndex], comparer);
      rightIndex++;
    }

    return result;
  }

  /// <summary>
  /// Строит пересечение двух отсортированных списков без дублей.
  /// </summary>
  /// <param name="left">Первый список.</param>
  /// <param name="right">Второй список.</param>
  /// <returns>Отсортированный список уникальных общих элементов.</returns>
  public static List<T> Intersect<T>(IReadOnlyList<T> left, IReadOnlyList<T> right)
  {
    List<T> result = new(Math.Min(left.Count, right.Count));

    Comparer<T> comparer = Comparer<T>.Default;

    int leftIndex = 0;
    int rightIndex = 0;

    while (leftIndex < left.Count && rightIndex < right.Count)
    {
      int comparison = comparer.Compare(left[leftIndex], right[rightIndex]);

      if (comparison == 0)
      {
        AddIfDifferentFromLast(result, left[leftIndex], comparer);

        leftIndex++;
        rightIndex++;

        continue;
      }

      if (comparison < 0)
        leftIndex++;
      else
        rightIndex++;
    }

    return result;
  }

  /// <summary>
  /// Добавляет значение в список, если оно отличается от последнего добавленного значения.
  /// </summary>
  /// <param name="items">Список значений.</param>
  /// <param name="value">Добавляемое значение.</param>
  /// <param name="comparer">Сравниватель значений.</param>
  private static void AddIfDifferentFromLast<T>(
    List<T> items,
    T value,
    Comparer<T> comparer)
  {
    if (items.Count == 0)
    {
      items.Add(value);
      return;
    }

    if (comparer.Compare(items[^1], value) != 0)
      items.Add(value);
  }
}
