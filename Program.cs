using System;
using System.Globalization;
using OOP_GeneticClass;
using OOP_GeneticClass.Models;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine($"\n 1) Value Holder");
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        var intHolder = new ValueHolder<int>(25);
        var textHolder = new ValueHolder<string>("C#");
        var moneyHolder = new ValueHolder<decimal>(149.99m);

        Console.WriteLine(intHolder.Value);
        Console.WriteLine(textHolder.Value);
        Console.WriteLine(moneyHolder.Value);

        intHolder.Show();
        textHolder.Show();
        moneyHolder.Show();

        Console.WriteLine($"\n 2) Named Value <TKey, TValue>:");
        var first = new NamedValue<int, string>(101, "Laptop");
        var second = new NamedValue<string, double>("Currency", 12450.50);

        first.Describe();
        second.Describe();

        Console.WriteLine($"\n 3) GenericQueue<T>:");
        var names = new GenericQueue<string>();
        names.Enqueue("Dilshon");
        names.Enqueue("Nodirxon");
        names.Enqueue("Zoxirshox");

        Console.WriteLine($"Count: {names.Count}");       
        Console.WriteLine($"Peek: {names.Peek()}");       
        Console.WriteLine($"Dequeue: {names.Dequeue()}"); 
        Console.WriteLine($"Count: {names.Count}");       

        var numbers = new GenericQueue<int>();
        numbers.Enqueue(20);
        numbers.Enqueue(40);
        numbers.Enqueue(60);

        Console.WriteLine($"Peek: {numbers.Peek()}");       
        Console.WriteLine($"Dequeue: {numbers.Dequeue()}"); 

        var empty = new GenericQueue<int>();
        try
        {
            empty.Dequeue();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Xato: {ex.Message}");
        }
    }
}