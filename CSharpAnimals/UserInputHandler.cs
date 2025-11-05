using System;
using System.Collections.Generic;

public class UserInputHandler
{
    private readonly List<ITalkable> zoo;

    public UserInputHandler(List<ITalkable> zoo)
    {
        this.zoo = zoo;
    }

    public void AddAnimalFromUser()
    {
        Console.WriteLine("What type of animal would you like to create? (dog, cat, teacher)");
        string type = Console.ReadLine()?.Trim().ToLower();

        try
        {
            switch (type)
            {
                case "dog":
                    Console.Write("Enter dog name: ");
                    string dogName = Console.ReadLine();
                    Console.Write("Is the dog friendly? (true/false): ");
                    bool friendly = bool.Parse(Console.ReadLine());
                    zoo.Add(new Dog(friendly, dogName));
                    break;

                case "cat":
                    Console.Write("Enter cat name: ");
                    string catName = Console.ReadLine();
                    Console.Write("How many mice has it killed? ");
                    int mice = int.Parse(Console.ReadLine());
                    zoo.Add(new Cat(mice, catName));
                    break;

                case "teacher":
                    Console.Write("Enter teacher name: ");
                    string teacherName = Console.ReadLine();
                    Console.Write("Enter teacher age: ");
                    int age = int.Parse(Console.ReadLine());
                    zoo.Add(new Teacher(age, teacherName));
                    break;

                default:
                    Console.WriteLine("Unknown type. Please enter dog, cat, or teacher.");
                    break;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Input error: {e.Message}");
        }
    }
}