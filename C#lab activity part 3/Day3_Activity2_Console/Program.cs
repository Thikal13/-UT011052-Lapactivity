namespace Day3_Activity3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number");
            int number = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 12; i++) {
                Console.WriteLine($"{i} X {number} = {number*i}");
            }
        }
    }
}
