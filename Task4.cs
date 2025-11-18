using System;

class Player
{
    public string playerName;
    public int level;
    public int health;

    // Default constructor
    public Player()
    {
        Console.WriteLine("Default constructor has been called");
    }

    // Parameterized constructor
    public Player(string name, int lvl, int hp)
    {
        playerName = name;
        level = lvl;
        health = hp;
    }
}

class Task4
{
    static void Main()
    {
        // Object using default constructor
        Player p1 = new Player();
        p1.playerName = "Unknown";
        p1.level = 1;
        p1.health = 100;

        Console.WriteLine("\nPlayer 1 Details:");
        Console.WriteLine($"Name: {p1.playerName}, Level: {p1.level}, Health: {p1.health}");

        // Object using parameterized constructor
        Player p2 = new Player("Bimash", 5, 250);

        Console.WriteLine("\nPlayer 2 Details:");
        Console.WriteLine($"Name: {p2.playerName}, Level: {p2.level}, Health: {p2.health}");
    }
}
