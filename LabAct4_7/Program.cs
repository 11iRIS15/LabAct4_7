using System;
using System.Collections.Generic;

class Activity7
{
    static void Main()
    {
        List<string> products = new List<string>();
        for (int i = 0; i < 8; i++)
        {
            Console.Write($"Enter product #{i + 1}: ");
            products.Add(Console.ReadLine());
        }

        Console.Write("\nEnter keyword to search: ");
        string keyword = Console.ReadLine().ToLower();

        var results = products.FindAll(p => p.ToLower().Contains(keyword));

        Console.WriteLine("\nSearch Results:");
        if (results.Count > 0)
            results.ForEach(Console.WriteLine);
        else
            Console.WriteLine("No products found.");
    }
}

