namespace Day2_Activity2_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your score");
            int score = int.Parse(Console.ReadLine());
            if (score < 0 && score > 100)
            {
                if (score >= 90)
                {
                    Console.WriteLine("Grade: A");
                }
                else if (score >= 80)
                {
                    Console.WriteLine("Grade: B");
                }
                else if (score >= 70)
                {
                    Console.WriteLine("Grade: C");
                }
                else if (score >= 60)
                {
                    Console.WriteLine("Grade: D");
                }
                else if (score <= 60)
                {
                    Console.WriteLine("Grade: F");
                }
            }
            else
            {
                Console.WriteLine("invalid score Enter again");
            }
        }
    }
}
