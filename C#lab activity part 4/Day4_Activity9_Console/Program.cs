using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Is 15 positive?: " + Validator.IsPositive(15));
        Console.WriteLine("Is -5 positive?: " + Validator.IsPositive(-5));

        Console.WriteLine("Is 25 between 10 and 50?: " + Validator.IsInRange(25, 10, 50));
        Console.WriteLine("Is 5 between 10 and 50?: " + Validator.IsInRange(5, 10, 50));

        Console.WriteLine("Is 'secret12' valid password?: " + Validator.IsPasswordValid("secret12"));
        Console.WriteLine("Is 'abc' valid password?: " + Validator.IsPasswordValid("abc"));
    }
}

public static class Validator
{
    public static bool IsPositive(double number)
    {
        return number > 0;
    }

    public static bool IsInRange(int number, int min, int max)
    {
        return number >= min && number <= max;
    }

    public static bool IsPasswordValid(string password)
    {
        return password != null && password.Length >= 8;
    }
}