using System;

class Program
{
    static void Main(string[] args)
    {
        double fahrenheitResult = TempConverter.CelsiusToFahrenheit(25);
        double celsiusResult = TempConverter.FahrenheitToCelsius(77);

        Console.WriteLine($"25°C to Fahrenheit: {fahrenheitResult}"); 
        Console.WriteLine($"77°F to Celsius: {celsiusResult}");       
    }
}

public static class TempConverter
{
    public static double CelsiusToFahrenheit(double celsius)
    {
        return (celsius * 9 / 5) + 32;
    }

    public static double FahrenheitToCelsius(double fahrenheit)
    {
        return (fahrenheit - 32) * 5 / 9;
    }
}