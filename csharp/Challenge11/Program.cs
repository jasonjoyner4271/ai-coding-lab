using System;

Console.WriteLine("AI Code Evaluation - Challenge 11\n");

ProcessOrder(50.00m, false);
ProcessOrder(100.00m, false);
ProcessOrder(75.00m, false);
ProcessOrder(40.00m, true);
ProcessOrder(0.00m, false);
ProcessOrder(-10.00m, true);
ProcessOrder(74.99m, false);
ProcessOrder(75.00m, false);
ProcessOrder(75.01m, false);

static void ProcessOrder(decimal subtotal, bool isPremium)
{
    if (subtotal <= 0)
    {
        Console.WriteLine("Order rejected.\n");
        return;
    }

    decimal discount = 0m;
    decimal shipping = 7.95m;

    if (subtotal >= 100m)
    {
        discount = subtotal * 0.10m;
    }

    decimal discountedTotal = subtotal - discount;

    if (discountedTotal >= 75m || isPremium)
    {
        shipping = 0m;
    }

    decimal finalTotal = discountedTotal + shipping;

    Console.WriteLine($"Subtotal: {subtotal:C}");
    Console.WriteLine($"Premium: {isPremium}");
    Console.WriteLine($"Discount: {discount:C}");
    Console.WriteLine($"Shipping: {shipping:C}");
    Console.WriteLine($"Final Total: {finalTotal:C}");
    Console.WriteLine();
}