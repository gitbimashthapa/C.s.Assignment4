using System;

class Task6
{
    static void Main()
    {
        Console.Write("Enter marks: ");
        int.TryParse(Console.ReadLine(), out int marks);

        Console.Write("Enter total: ");
        int.TryParse(Console.ReadLine(), out int total);

        // BREAKPOINT 1 → Set breakpoint HERE
        // percentage calculation (incorrect due to integer division)
        double percentage = marks / total * 100;

        // BREAKPOINT 2 → Set breakpoint HERE
        Console.WriteLine("Percentage: " + percentage);
    }
}
