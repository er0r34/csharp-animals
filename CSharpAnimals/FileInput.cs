using System;
using System.IO;

public class FileInput
{
    private StreamReader reader;
    private readonly string fileName;

    public FileInput(string fileName)
    {
        this.fileName = fileName;
        try
        {
            reader = new StreamReader(fileName);
        }
        catch (Exception e)
        {
            Console.WriteLine($"File Open Error: {fileName} {e}");
        }
    }

    public void FileRead()
    {
        try
        {
            string line;
            while ((line = reader?.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"File Read Error: {fileName} {e}");
        }
    }

    public string FileReadLine()
    {
        try
        {
            return reader?.ReadLine();
        }
        catch (Exception e)
        {
            Console.WriteLine($"File Read Error: {fileName} {e}");
            return null;
        }
    }

    public void FileClose()
    {
        try
        {
            reader?.Close();
        }
        catch (Exception e)
        {
            Console.WriteLine($"File Close Error: {fileName} {e}");
        }
    }
}