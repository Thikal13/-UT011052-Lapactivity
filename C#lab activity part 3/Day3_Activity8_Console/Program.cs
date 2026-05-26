namespace Day3_Activity8_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int totalrow = 5;
            for (int row = 0; row <= totalrow; row++) 
            {
                for (int col = 0; col <= row; col++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }    
    }
}
