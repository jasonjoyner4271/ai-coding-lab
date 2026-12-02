using System;
using System.Collections.Generic;

Console.WriteLine("AI Code Evaluation - Challenge 5");

List<int> quantities = new()
{
    1, 1, 1, 1, 1, 1, 1, 1, 1
};

decimal revenue = CalculateRevenue(quantities, 25.00m);

Console.WriteLine($"\nTotal revenue: {revenue:C2}");

static decimal CalculateRevenue(
    List<int> quantities, decimal unitPrice)
{
    decimal totalRevenue = 0;
    int transactionCount = 0;

    foreach (int quantity in quantities)
    {
        transactionCount++;

        decimal transactionTotal = quantity * unitPrice;

        totalRevenue += transactionTotal;

        Console.WriteLine(
            $"Transaction {transactionCount}: " +
            $"{transactionTotal:C2} | " +
            $"Running total: {totalRevenue:C2}");
    }

    return totalRevenue;
}