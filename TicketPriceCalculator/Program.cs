using System;

namespace TicketPriceAssistant
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Movie Ticket Price Assistant";
            bool continueApp = true;

            while (continueApp)
            {
                
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n============== MOVIE TICKET PRICE CALCULATOR =====================\n".ToUpper());
                Console.ResetColor();

                Console.Write("Enter your age to check ticket price: ");
                bool validAge = int.TryParse(Console.ReadLine(), out int age);

                if (!validAge || age < 0 || age > 120)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input! Please enter a realistic age between 0 and 120.");
                    Console.ResetColor();
                }
                else
                {
                    if (age <= 12 || age >= 65)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n🎉 You qualify for a discount!");
                        Console.WriteLine("Your ticket price is: GHC 7");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("\nStandard ticket price applies.");
                        Console.WriteLine("Your ticket price is: GHC 10");
                    }

                    Console.ResetColor();
                }

                
                Console.Write("\nPress 'R' to check another age or 'E' to exit: ");
                string choice = Console.ReadLine().Trim().ToUpper();

                if (choice != "R")
                {
                    continueApp = false;
                }

                Console.Clear(); 
            }

            Console.WriteLine("Thank you for using the Ticket Price Assistant!");
        }
    }
}
