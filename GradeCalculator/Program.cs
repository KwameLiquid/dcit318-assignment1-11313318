using System;

namespace GradeCheckerApp
{
    class Program
    {
        
        static string GetLetterGrade(int score)
        {
            if (score >= 90 && score <= 100)
                return "A";
            else if (score >= 80)
                return "B";
            else if (score >= 70)
                return "C";
            else if (score >= 60)
                return "D";
            else
                return "F";
        }

        
        static void DisplayColoredGrade(string grade)
        {
            switch (grade)
            {
                case "A":
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    break;
                case "B":
                    Console.ForegroundColor = ConsoleColor.Blue;
                    break;
                case "C":
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case "D":
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    break;
                case "F":
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                default:
                    Console.ResetColor();
                    break;
            }

            Console.WriteLine($"\nYour letter grade is: {grade}");
            Console.ResetColor();
        }

        static void Main(string[] args)
        {
            Console.Title = "Grade Checker";

            bool continueProgram = true;

            while (continueProgram)
            {
            
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n=== GRADE CALCULATOR ===\n".ToUpper());
                Console.ResetColor();

                Console.Write("Enter your numerical grade to be graded: ");
                int userGrade;
                bool isValid = int.TryParse(Console.ReadLine(), out userGrade);

                if (!isValid || userGrade < 0 || userGrade > 100)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid input! Please enter a number between 0 and 100.");
                    Console.ResetColor();
                }
                else
                {
                    string letter = GetLetterGrade(userGrade);
                    DisplayColoredGrade(letter);
                }

            
                Console.Write("\nPress 'R' to check another grade or 'E' to exit: ");
                string choice = Console.ReadLine().Trim().ToUpper();

                if (choice == "E")
                {
                    continueProgram = false;
                }

                Console.Clear(); 
            }

            Console.WriteLine("Thank you for using Grade Checker. Goodbye!");
        }
    }
}
