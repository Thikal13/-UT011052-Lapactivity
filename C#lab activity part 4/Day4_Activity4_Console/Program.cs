using System;

class Program
{
    static string ReverseString(string text)
    {
        string reversed = "";

        for (int i = text.Length - 1; i >= 0; i--)
        {
            reversed += text[i];
        }

        return reversed;
    }

    static void Main()
    {
        Console.WriteLine(ReverseString("hello"));
    }
}