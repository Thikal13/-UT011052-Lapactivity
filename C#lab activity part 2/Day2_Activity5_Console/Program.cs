using System.ComponentModel.Design;

namespace Day2_Activity5_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double basePrice = 12.50;
            double finalprice = basePrice;
            Console.WriteLine("Enter your age");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Are you a student (yes or no)");
            string student = Console.ReadLine();
            if (age <= 12 || age >= 60)
            {
                finalprice = basePrice * 0.50;
            }
            else if (student == "yes")
            {
                finalprice = basePrice * 0.75;
            }
            else
            {
                finalprice = basePrice;
            }
            Console.WriteLine("Final ticket price : $ " + finalprice);
        }   
    }
}
