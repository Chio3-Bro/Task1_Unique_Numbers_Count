using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        string filePath = "numbers.txt";

        if(!File.Exists(filePath))
        {
            Console.WriteLine($"file under \"{filePath}\" not found.");
            return;
        }
        List<int> numbers = File.ReadAllText(filePath)
                                 .Split(new[] { ' ', '\n', '\r', '\t' },
                                        StringSplitOptions.RemoveEmptyEntries)
                                 .Select(int.Parse)
                                 .ToList();

        int uniqueCount = numbers
                            .AsParallel()
                            .Distinct()
                            .Count();

        Console.WriteLine($"unique numbers count | {uniqueCount}");
    }
}