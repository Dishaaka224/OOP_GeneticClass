using System;
namespace OOP_GeneticClass.Models;

public static class TemperatureConvert
{
    public static double CelsiusToFahrenheit(double celsius)
    => (celsius * 9 / 5) + 32;
    public static double FahrenheitToCelsius(double fahrenheit)
    => (fahrenheit - 32) * 5 / 9;
    public static double CelsiusToKelvin(double celsius)
    => celsius + 273.15;
}