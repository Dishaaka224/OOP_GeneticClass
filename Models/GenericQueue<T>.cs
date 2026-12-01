using System;
using System.Collections.Generic;
namespace OOP_GeneticClass;

public class GenericQueue<T>
{
    private readonly List<T> _items = new List<T>();

    public int Count => _items.Count;

    public void Enqueue(T item)
    {
        _items.Add(item);
    }

    public T Dequeue()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Navbat bo'sh.");

        T first = _items[0];
        _items.RemoveAt(0);
        return first;
    }

    public T Peek()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Navbat bo'sh.");

        return _items[0]; 
    }
}