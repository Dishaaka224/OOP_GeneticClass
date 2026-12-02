using System;
namespace OOP_GeneticClass.Models;

public static class CollectionExtension
{
    public static bool HasItems<T>(this List<T> ? items)
    => items != null && items.Count > 0;
    public static int CountGreaterThan(this List<int> ? items, int value)
    {    
        int count = 0;

        if (items != null)
        {
            foreach (var n in items)
                if (n > value)
                    count++;
        }

        return count;
    }
    public static List<T> TakeFirst<T>(this List<T> items, int count)
    {
        var result = new List<T>();
        for (int i = 0; i < count && i < items.Count; i++)
            result.Add(items[i]);
        return result;
    }
}