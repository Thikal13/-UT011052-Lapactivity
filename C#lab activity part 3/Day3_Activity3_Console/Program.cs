namespace Day3_Activity3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string secret = "csharp";
            string guess = "";

            Console.WriteLine("guess the secret word :");
            while (guess != secret)
            {
                guess = Console.ReadLine();
                if (guess != secret)
                {
                    Console.WriteLine("wrong guess");
                }
                
            }
            Console.WriteLine("correct you gussed ");
        }
    }

}
