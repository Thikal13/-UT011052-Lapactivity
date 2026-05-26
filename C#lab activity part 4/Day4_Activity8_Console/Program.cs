using System;

class Program
{
    static void Main(string[] args)
    {
        Greet();

        Greet("Alex");

        Greet("Sam", 3);
    }

    public static void Greet()
    {
        Console.WriteLine("Hello, guest!");
    }

    public static void Greet(string name)
    {
        Console.WriteLine($"Hello, {name}!");
    }

    public static void Greet(string name, int times)
    {
        for (int i = 0; i < times; i++)
        {
            Console.WriteLine($"Hello, {name}!");
        }
    }
}