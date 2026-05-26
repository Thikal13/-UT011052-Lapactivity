namespace Day1_Activity4_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            double num1 = double.Parse ( Console.ReadLine());
            Console.WriteLine("Enter a number");
            double num2 = double.Parse ( Console.ReadLine());
            double sum =  num1 + num2;
            double difference = num1 - num2;
            double production = num1 * num2;
            double quotient =(num1 /num2);
            Console.WriteLine(sum);
            Console.WriteLine(difference);
            Console.WriteLine(production);
            Console.WriteLine(quotient);
        }
    }
}

