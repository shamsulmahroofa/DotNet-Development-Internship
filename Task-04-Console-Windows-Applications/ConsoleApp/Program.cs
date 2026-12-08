
using System;

namespace ConsoleApp;

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Student Grade Calculator";

        Console.WriteLine("==================================");
        Console.WriteLine("      STUDENT GRADE CALCULATOR");
        Console.WriteLine("==================================");

        if (args.Length > 0)
        {
            Console.WriteLine($"Command-line argument: {args[0]}");
        }

        Console.Write("Enter student name: ");
        string name = Console.ReadLine() ?? "Unknown";

        Console.Write("Enter first mark: ");
        if (!double.TryParse(Console.ReadLine(), out double mark1))
        {
            Console.WriteLine("Invalid mark!");
            return;
        }

        Console.Write("Enter second mark: ");
        if (!double.TryParse(Console.ReadLine(), out double mark2))
        {
            Console.WriteLine("Invalid mark!");
            return;
        }

        Console.Write("Enter third mark: ");
        if (!double.TryParse(Console.ReadLine(), out double mark3))
        {
            Console.WriteLine("Invalid mark!");
            return;
        }

        if (mark1 < 0 || mark1 > 100 ||
            mark2 < 0 || mark2 > 100 ||
            mark3 < 0 || mark3 > 100)
        {
            Console.WriteLine("Marks must be between 0 and 100.");
            return;
        }

        double average = (mark1 + mark2 + mark3) / 3;

        string grade = average >= 75 ? "A" :
                       average >= 65 ? "B" :
                       average >= 55 ? "C" :
                       average >= 35 ? "S" : "F";

        Console.WriteLine("\n========== RESULT ==========");
        Console.WriteLine($"Student Name : {name}");
        Console.WriteLine($"Average      : {average:F2}");
        Console.WriteLine($"Grade        : {grade}");
        Console.WriteLine("============================");

        Console.WriteLine("\nCalculation completed successfully.");
        Console.ReadKey();
    }
}

