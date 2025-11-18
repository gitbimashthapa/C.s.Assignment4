using System;

// Enum
enum DayType
{
    Weekday,
    Weekend
}

// Record
public record Book(string title, string author, double price);

class Task5
{
    static void Main()
    {
        // Ask user for day
        Console.Write("Enter a day: ");
        string day = Console.ReadLine()!.Trim().ToLower();

        DayType result;

        // Friday or Saturday → Weekend
        if (day == "friday" || day == "saturday")
            result = DayType.Weekend;
        else
            result = DayType.Weekday;

        Console.WriteLine("It is: " + result);

        // Record object
        Book b1 = new Book("Muna Madan", "Laxmi prasad devkota", 799.99);

        // Create second object using with-expression
        Book b2 = b1 with { title = "Atomic Habits", price = 999.99 };

        Console.WriteLine("\nBook 1 Details:");
        Console.WriteLine($"Title: {b1.title}, Author: {b1.author}, Price: {b1.price}");

        // Deconstruct record
        var (title, author, price) = b2;

        Console.WriteLine("\nBook 2 (Deconstructed):");
        Console.WriteLine($"Title: {title}, Author: {author}, Price: {price}");
    }
}
