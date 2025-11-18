using System;

class ParameterDemo
{
    public void Increase(ref int number)
    {
        number += 10;
    }

    public void GetFullName(out string fullname)
    {
        fullname = "Bimash Thapa"; // assign inside method
    }

    public int SumAll(params int[] numbers)
    {
        int total = 0;
        foreach (int n in numbers)
            total += n;
        return total;
    }
}

class Task3
{
    static void Main()
    {
        ParameterDemo demo = new ParameterDemo();

        // ref example
        int value = 20;
        demo.Increase(ref value);
        Console.WriteLine("After Increase: " + value);

        // out example
        demo.GetFullName(out string fullName);
        Console.WriteLine("Full Name: " + fullName);

        // params example
        int sum = demo.SumAll(1, 2, 3, 4, 5);
        Console.WriteLine("Sum of all numbers: " + sum);
    }
}
