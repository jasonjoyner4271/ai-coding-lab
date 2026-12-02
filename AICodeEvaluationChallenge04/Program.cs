using System;
using System.Collections.Generic;

Console.WriteLine("AI Code Evaluation - Challenge 4");

Dictionary<string, int> inventory = new()
{
    { "Strap Lok", 10 },
    { "Inner Lok 8", 10 },
    { "Trim Lok", 10 }
};

ProcessPurchase(inventory, "Strap Lok", 3);
ProcessPurchase(inventory, "Strap Lok", 4);
ProcessPurchase(inventory, "Inner Lok 8", 11);
ProcessPurchase(inventory, "Trim Lok", -2);
ProcessPurchase(inventory, "Trim Lok", 0);
ProcessPurchase(inventory, "Strap Lok", 3);
ProcessPurchase(inventory, "Strap Lok", 1);

Console.WriteLine("\nFinal Inventory:");

foreach (var product in inventory)
{
    Console.WriteLine($"{product.Key}: {product.Value}");
}

static void ProcessPurchase(
    Dictionary<string, int> inventory,
    string product,
    int quantity)
{
    if (!inventory.ContainsKey(product))
    {
        Console.WriteLine("Product not found.");
        return;
    }

    if (quantity <= 0)
    {
        Console.WriteLine("Invalid quantity.");
        return;
    }

    if (quantity > inventory[product])
    {
        Console.WriteLine("Insufficient inventory.");
        return;
    }

    inventory[product] -= quantity;

    Console.WriteLine(
        $"Purchased {quantity} of {product}. " +
        $"Remaining: {inventory[product]}");
}