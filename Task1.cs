using System;

class Student
{
    // Instance fields
    public string Name;
    public int Age;
    public string Address;

    // Static field
    public static string SchoolName = "DVM School";
}

class Task1
{
    static void Main()
    {
        // Object 1
        Student s1 = new Student();
        s1.Name = "Bimash";
        s1.Age = 22;
        s1.Address = "Kathmandu";

        // Object 2
        Student s2 = new Student();
        s2.Name = "Bibek";
        s2.Age = 19;
        s2.Address = "Pokhara";

        // Display object 1
        Console.WriteLine("Student 1:");
        Console.WriteLine("Name: " + s1.Name);
        Console.WriteLine("Age: " + s1.Age);
        Console.WriteLine("Address: " + s1.Address);
        Console.WriteLine("School: " + Student.SchoolName);

        Console.WriteLine();

        // Display object 2
        Console.WriteLine("Student 2:");
        Console.WriteLine("Name: " + s2.Name);
        Console.WriteLine("Age: " + s2.Age);
        Console.WriteLine("Address: " + s2.Address);
        Console.WriteLine("School: " + Student.SchoolName);
    }
}
