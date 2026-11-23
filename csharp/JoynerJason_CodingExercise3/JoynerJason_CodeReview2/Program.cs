
using System;
using System.Collections.Generic;

record Purchase(string Customer, decimal Amount);

class Program
{
    static void Main()
    {
        var purchases = new List<Purchase>
        {
            new("Mike", 24.00m),
            new("Chris", 9.00m),
            new("Mike", 18.00m),
            new("Chris", 21.00m),
            new("Mike", 10.00m),
            new("Mike", 0m),
            new("Chris", -15m),
            new("David", 35m)
        };

        var points = new Dictionary<string, int>();

        foreach (var purchase in purchases)
        {
            if (purchase.Amount <= 0)
            {
                Console.WriteLine("INVALID PURCHASE");
                continue;
            }

            if (!points.ContainsKey(purchase.Customer))
            {
                points[purchase.Customer] = 0;
            }

            int earned = (int)(purchase.Amount / 10m);
            points[purchase.Customer] += earned;

            Console.WriteLine(
                $"{purchase.Customer}: Earned {earned} points");
        }

        Console.WriteLine("\nFinal Loyalty Points:");

        foreach (var customer in points)
        {
            Console.WriteLine(
                $"{customer.Key}: {customer.Value} points");
        }
    }
}
