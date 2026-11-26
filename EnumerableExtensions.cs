using System.Collections;

namespace DelegatesAndEvents;

public static class EnumerableExtensions
{
    public static T GetMax<T>(this IEnumerable collection, Func<T, float> convertToNumber)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(collection);
        ArgumentNullException.ThrowIfNull(convertToNumber);

        T? maxItem = null;
        float maxValue = 0;

        foreach (T item in collection)
        {
            ArgumentNullException.ThrowIfNull(item);
            float value = convertToNumber(item);
            if (maxItem is null || value.CompareTo(maxValue) > 0)
            {
                maxItem = item;
                maxValue = value;
            }
        }

        return maxItem ?? throw new InvalidOperationException("Коллекция пуста.");
    }
}
