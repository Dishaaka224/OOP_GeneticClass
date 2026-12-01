using System;

namespace OOP_GeneticClass.Models;

public class NamedValue<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }

    public NamedValue(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }

    public void Describe()
    {
        if (Value is double d)
        {
            Console.WriteLine($"Kalit: {Key}, Qiymat: {d:F2}");
        }
        else
        {
            Console.WriteLine($"Kalit: {Key}, Qiymat: {Value}");
        }
    }
}