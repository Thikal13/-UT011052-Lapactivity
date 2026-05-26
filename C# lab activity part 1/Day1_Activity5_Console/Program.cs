namespace Day1_Activity1_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the width of a rectangle");
            int width = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the height of a rectangle");
            int height = int.Parse(Console.ReadLine());
            int area = (width * height);
            Console.WriteLine("the Area of rectangle = " + area);
            Console.WriteLine("Enter the radius of the circle");
            int radius = int.Parse(Console.ReadLine());
            int Area = 22 / 7 * radius * radius;
            Console.WriteLine("the Area of the circle =" + Area);
        }
    }
}

;
