using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter your name: ");
        string userInput = Console.ReadLine();

        GreetUser(userInput);
    }
    static void GreetUser(string name)
    {
        Console.WriteLine($"Hello, {name}!");
    }
}