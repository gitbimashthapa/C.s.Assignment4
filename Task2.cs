using System;

class Calculator
{
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome, here is calculator Application");
    }

    public int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    public int Multiply(int num1, int num2 = 1)
    {
        return num1 * num2;
    }
}

class Task2
{
    static void Main()
    {
        Calculator calc = new Calculator();

        calc.PrintWelcome();

        int sum = calc.Add(5, 10);
        int mul1 = calc.Multiply(4, 3);
        int mul2 = calc.Multiply(7); // num2 uses default value 1

        Console.WriteLine("Addition: " + sum);
        Console.WriteLine("Multiplication (4 * 3): " + mul1);
        Console.WriteLine("Multiplication (7 * default): " + mul2);
    }
}
