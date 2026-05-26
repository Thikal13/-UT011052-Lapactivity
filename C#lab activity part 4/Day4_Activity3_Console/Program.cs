using System;

class Program
{
    static void Main(string[] args)
    {
        int a = 10;
        int b = 5;

        Console.WriteLine($"Addition ({a} + {b}): " + Add(a, b));
        Console.WriteLine($"Subtraction ({a} - {b}): " + Subtract(a, b));
        Console.WriteLine($"Multiplication ({a} * {b}): " + Multiply(a, b));
        Console.WriteLine($"Division ({a} / {b}): " + Divide(a, b));
    }

    static int Add(int a, int b) => a + b;

    static int Subtract(int a, int b) => a - b;

    static int Multiply(int a, int b) => a * b;

    static double Divide(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Cannot divide by zero!");
            return 0;
        }
        return a / b;
    }
}