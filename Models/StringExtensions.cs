using System;
namespace OOP_GeneticClass.Models;

public static  class StringExtensions
{
    public static bool IsBank(this string? value)
    =>string.IsNullOrWhiteSpace(value);
    public static string RemoveSpaces(this string? value)
    => value.Replace(" ", "");
    public static string ToInitials(this string value)
    {
        var words = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var result = "";

        foreach (var word in words)
            result += char.ToUpper(word[0]);

        return result;
    }
}