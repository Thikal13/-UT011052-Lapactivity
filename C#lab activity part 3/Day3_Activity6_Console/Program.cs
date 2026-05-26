namespace Day3_Activity6_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int number = int.Parse(Console.ReadLine());
            for (int i = 1; i <=1000; i++) 
            {
                if (i % number == 0)
                {
                    Console.WriteLine(  i  + " current number i is a multiple of the user's number");
                    break;
                }
            }
        }
    }
}
