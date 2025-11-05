using System;
using System.Collections.Generic;

class Program
{
    private static readonly FileOutput outFile = new FileOutput("animals.txt");
    private static readonly FileInput inFile = new FileInput("animals.txt");

    static void Main(string[] args)
    {
        List<ITalkable> zoo = new List<ITalkable>();

        // Replaced lines
        var inputHandler = new UserInputHandler(zoo);
        inputHandler.AddAnimalFromUser();

        foreach (ITalkable thing in zoo)
        {
            PrintOut(thing);
        }

        outFile.FileClose();
        inFile.FileRead();
        inFile.FileClose();

        var indata = new FileInput("animals.txt");
        string line;
        while ((line = indata.FileReadLine()) != null)
        {
            Console.WriteLine(line);
        }
        indata.FileClose();
    }

    public static void PrintOut(ITalkable p)
    {
        Console.WriteLine($"{p.GetName()} says={p.Talk()}");
        outFile.FileWrite($"{p.GetName()} | {p.Talk()}");
    }
}