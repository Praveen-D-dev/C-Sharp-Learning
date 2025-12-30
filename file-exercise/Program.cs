using System;
using System.IO;

class Program
{
    static void Main()
    {
        // Write using StreamWriter
        using (StreamWriter sw = new StreamWriter("data.txt"))
        {
            sw.WriteLine("Line 1");
            sw.WriteLine("Line 2");
            sw.WriteLine("Line 3");
        }

        // Read using StreamReader
        using (StreamReader sr = new StreamReader("data.txt"))
        {
            string line;
            Console.WriteLine("File Content:");
            while ((line = sr.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }
    }
}
