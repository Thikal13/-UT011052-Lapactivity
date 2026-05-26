namespace Day1_Activity3_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write(" Enter a Temperature in Celsius.");
            double celsius = double.Parse(Console.ReadLine());
            double fahrenheit = (celsius * 9 / 5) + 32;
            Console.WriteLine(celsius +" "+ "is equel to" +" " + fahrenheit + "°F");
        }
    }
}
