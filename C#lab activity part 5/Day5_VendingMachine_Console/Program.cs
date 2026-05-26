using System;

namespace Day5_VendingMachine_Console
{
    class Program
    {
        static void Main(string[] args)
        {
            string itemName1 = "Crisps";
            double itemPrice1 = 1.50;
            int itemStock1 = 5;

            string itemName2 = "Chocolate Bar";
            double itemPrice2 = 1.25;
            int itemStock2 = 7;

            string itemName3 = "Soda Can";
            double itemPrice3 = 2.00;
            int itemStock3 = 3;

            double userBalance = 0.0;

            int userChoice;

            do
            {
                Console.Clear();
                Console.WriteLine("===== VENDING MACHINE =====");
                DisplayAllItems(
                    itemName1, itemPrice1, itemStock1,
                    itemName2, itemPrice2, itemStock2,
                    itemName3, itemPrice3, itemStock3
                );

                Console.WriteLine("4. Exit");
                Console.WriteLine();

                userChoice = GetUserChoice();

                switch (userChoice)
                {
                    case 1:
                        Console.WriteLine($"You selected {itemName1}.");

                        double oldBalance1 = userBalance;

                        userBalance = ProcessTransaction(
                            itemPrice1,
                            itemStock1,
                            userBalance
                        );

                        if (userBalance != oldBalance1 || itemPrice1 == 0)
                        {
                            itemStock1--;
                        }

                        break;

                    case 2:
                        Console.WriteLine($"You selected {itemName2}.");

                        double oldBalance2 = userBalance;

                        userBalance = ProcessTransaction(
                            itemPrice2,
                            itemStock2,
                            userBalance
                        );

                        if (userBalance != oldBalance2 || itemPrice2 == 0)
                        {
                            itemStock2--;
                        }

                        break;

                    case 3:
                        Console.WriteLine($"You selected {itemName3}.");

                        double oldBalance3 = userBalance;

                        userBalance = ProcessTransaction(
                            itemPrice3,
                            itemStock3,
                            userBalance
                        );

                        if (userBalance != oldBalance3 || itemPrice3 == 0)
                        {
                            itemStock3--;
                        }

                        break;

                    case 4:
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid selection.");
                        break;
                }

                if (userChoice != 4)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }

            } while (userChoice != 4);
        }
        public static void DisplayMenu(
            int itemNumber,
            string name,
            double price,
            int stock)
        {
            Console.WriteLine(
                $"{itemNumber}. {name} | Price: ${price:F2} | Stock: {stock}"
            );
        }

        public static void DisplayAllItems(
            string name1, double price1, int stock1,
            string name2, double price2, int stock2,
            string name3, double price3, int stock3)
        {
            DisplayMenu(1, name1, price1, stock1);
            DisplayMenu(2, name2, price2, stock2);
            DisplayMenu(3, name3, price3, stock3);
        }

        public static int GetUserChoice()
        {
            Console.Write("Enter your choice: ");

            string input = Console.ReadLine();

            bool isValid = int.TryParse(input, out int choice);

            if (!isValid)
            {
                return -1;
            }

            if (choice < 1 || choice > 4)
            {
                return -1;
            }

            return choice;
        }

        public static double ProcessTransaction(
            double itemPrice,
            int itemStock,
            double currentBalance)
        {
            if (itemStock <= 0)
            {
                Console.WriteLine("Item is out of stock.");
                return currentBalance;
            }

            Console.Write("Insert money: $");

            string input = Console.ReadLine();

            bool isMoneyValid = double.TryParse(input, out double insertedMoney);

            if (!isMoneyValid)
            {
                Console.WriteLine("Invalid money input.");
                return currentBalance;
            }


            if (insertedMoney < itemPrice)
            {
                Console.WriteLine("Insufficient funds.");
                return currentBalance;
            }

            double change = insertedMoney - itemPrice;

            Console.WriteLine("Transaction successful!");
            Console.WriteLine($"Your change is: ${change:F2}");
            return currentBalance + itemPrice;
        }
    }
}