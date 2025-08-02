using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter side A: ");
        string? inputA = Console.ReadLine();
        double a = inputA != null ? double.Parse(inputA) : 0;

        Console.Write("Enter side B: ");
        string? inputB = Console.ReadLine();
        double b = inputB != null ? double.Parse(inputB) : 0;

        Console.Write("Enter side C: ");
        string? inputC = Console.ReadLine();
        double c = inputC != null ? double.Parse(inputC) : 0;

        if (a == b && b == c)
            Console.WriteLine("Triangle is Equilateral");
        else if (a == b || b == c || a == c)
            Console.WriteLine("Triangle is Isosceles");
        else
            Console.WriteLine("Triangle is Scalene");
    }
}
