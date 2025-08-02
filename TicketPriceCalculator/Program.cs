using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your age: ");
        string? input = Console.ReadLine();
        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Invalid input. Please enter a valid age.");
            return;
        }
        int age = int.Parse(input);

        if (age <= 12 || age >= 65)
            Console.WriteLine("Ticket price: GHC7");
        else
            Console.WriteLine("Ticket price: GHC10");
    }
}
