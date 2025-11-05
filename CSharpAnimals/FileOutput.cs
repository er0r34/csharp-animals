using System;
using System.IO;

public class FileOutput
{
    private StreamWriter writer;
    private readonly string fileName;

    public FileOutput(string fileName)
    {
        this.fileName = fileName;
        try
        {
            writer = new StreamWriter(fileName);
        }
        catch (Exception e)
        {
            Console.WriteLine($"File Open Error: {fileName} {e}");
        }
    }

    public void FileWrite(string line)
    {
        try
        {
            writer?.WriteLine(line);
        }
        catch (Exception e)
        {
            Console.WriteLine($"File Write Error: {fileName} {e}");
        }
    }

    public void FileClose()
    {
        try
        {
            writer?.Close();
        }
        catch (Exception e)
        {
            Console.WriteLine($"File Close Error: {fileName} {e}");
        }
    }
}