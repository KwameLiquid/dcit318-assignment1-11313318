using System;

namespace TriangleIdentifier
{
    class Program
    {
       
        static string IdentifyTriangle(double a, double b, double c)
        {
            if (a == b && b == c)
                return "Equilateral";
            else if (a == b || b == c || a == c)
                return "Isosceles";
            else
                return "Scalene";
        }

 
        static bool IsTriangleValid(double x, double y, double z)
        {
            return (x + y > z) && (y + z > x) && (x + z > y);
        }

        static void Main(string[] args)
        {
            Console.Title = "Triangle Type Identifier";
            bool continueProgram = true;

            while (continueProgram)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n=== TRIANGLE TYPE IDENTIFIER ===\n".ToUpper());
                Console.ResetColor();

                try
                {
                    Console.Write("Enter side A: ");
                    double sideA = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter side B: ");
                    double sideB = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter side C: ");
                    double sideC = Convert.ToDouble(Console.ReadLine());

                    if (sideA <= 0 || sideB <= 0 || sideC <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Sides must be greater than 0.");
                    }
                    else if (!IsTriangleValid(sideA, sideB, sideC))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("The sides entered cannot form a valid triangle.");
                    }
                    else
                    {
                        string triangleType = IdentifyTriangle(sideA, sideB, sideC);

                        switch (triangleType)
                        {
                            case "Equilateral":
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                break;
                            case "Isosceles":
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                break;
                            case "Scalene":
                                Console.ForegroundColor = ConsoleColor.Magenta;
                                break;
                            default:
                                Console.ResetColor();
                                break;
                        }

                        Console.WriteLine($"\nThe triangle is: {triangleType}");
                    }
                }
                catch (FormatException)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input! Please enter numeric values only.");
                }

                Console.ResetColor();

                Console.Write("\nPress 'R' to test another triangle or 'E' to exit: ");
                string choice = Console.ReadLine().Trim().ToUpper();

                if (choice != "R")
                {
                    continueProgram = false;
                }

                Console.Clear();
            }

            Console.WriteLine("Thank you for using the Triangle Type Identifier!");
        }
    }
}
