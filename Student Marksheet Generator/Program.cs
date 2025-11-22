using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

class StudentMarksheet
{
    static void Main()
    {
        Console.WriteLine("= Student Marksheet Generator =");

        // Input
        Console.Write("Enter Student Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter English Marks: ");
        int english = int.Parse(Console.ReadLine());

        Console.Write("Enter Maths Marks: ");
        int maths = int.Parse(Console.ReadLine());

        Console.Write("Enter Science Marks: ");
        int science = int.Parse(Console.ReadLine());

        // Calculations
        int total = english + maths + science;
        double average = total / 3.0;
        string grade = GetGrade(average);

        // Output
        Console.WriteLine("\n===== Marksheet =====");
        Console.WriteLine($"Name       : {name}");
        Console.WriteLine($"English    : {english}");
        Console.WriteLine($"Maths      : {maths}");
        Console.WriteLine($"Science    : {science}");
        Console.WriteLine($"Total      : {total}");
        Console.WriteLine($"Average    : {average:F2}");
        Console.WriteLine($"Grade      : {grade}");
    }

    static string GetGrade(double avg)
    {
        if (avg >= 90) return "A+";
        else if (avg >= 75) return "A";
        else if (avg >= 60) return "B";
        else if (avg >= 45) return "C";
        else return "Fail";
    }
}
