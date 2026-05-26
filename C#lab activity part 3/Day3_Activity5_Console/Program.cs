using System.Transactions;

namespace e_Day3_Activity5_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string choice;

            do
            {
                Console.WriteLine("-----Menu-----");
                Console.WriteLine("1. Say Hello");
                Console.WriteLine("2. Say Goodbye");
                Console.WriteLine("3. Exit");
                Console.Write("Enter your option: ");

                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Hello, how are you?");
                        break;

                    case "2":
                        Console.WriteLine("Good bye, nice to meet you.");
                        break;

                    case "3":
                        Console.WriteLine("Thank you!");
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

                Console.WriteLine();

            } while (choice != "3");
        }
    }
}