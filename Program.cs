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

        var emptyQueue = new GenericQueue<int>();
        try
        {
            emptyQueue.Dequeue();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Xato: {ex.Message}");
        }
        Console.WriteLine($"\n Temperature Conversion:");

        Console.WriteLine(TemperatureConvert.CelsiusToFahrenheit(0));
        Console.WriteLine(TemperatureConvert.CelsiusToFahrenheit(100));
        Console.WriteLine(TemperatureConvert.FahrenheitToCelsius(32));
        Console.WriteLine(TemperatureConvert.CelsiusToKelvin(25));

        Console.WriteLine($"\n String Extensions:");
        string? nothing = null;
        Console.WriteLine(nothing.IsBank());
        Console.WriteLine("   ".IsBank());
        Console.WriteLine("C#   Course".RemoveSpaces());
        Console.WriteLine("Ali Valiyev".ToInitials());
        Console.WriteLine("  Ali    Valiyev  ".ToInitials());

        Console.WriteLine($"\n CollectionExtensions:");
        var empty = new List<int>();
        List<int>? nothingList = null;
        var numbers1 = new List<int> { 10, 20, 30 };
        var list = new List<int> { 1, 2, 3, 4 };
        var firstTwo = list.TakeFirst(2);

        Console.WriteLine($"HasItems (empty): {empty.HasItems()}");          // False
        Console.WriteLine($"HasItems (null): {nothingList.HasItems()}");     // False
        Console.WriteLine($"CountGreaterThan: {numbers1.CountGreaterThan(15)}"); // 2
        Console.WriteLine(string.Join(", ", firstTwo));                      // 1, 2
    }
}