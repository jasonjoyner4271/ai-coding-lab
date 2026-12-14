using System;

Console.WriteLine("AI Code Evaluation - Challenge 12\n");

int stock = 12;
int reorderLevel = 5;
bool reorderPending = false;

SellCoffee(4);
SellCoffee(3);
SellCoffee(2);
ReceiveCoffee(10);
SellCoffee(8);
SellCoffee(20);
SellCoffee(0);
SellCoffee(-1);
ReceiveCoffee(0);
ReceiveCoffee(-1);
DisplayStatus();
SellCoffee(5);

void SellCoffee(int quantity)
{
    Console.WriteLine($"Requested: {quantity}");

    if (quantity <= 0 || quantity > stock)
    {
        Console.WriteLine("Sale rejected.\n");
        return;
    }

    stock -= quantity;

    Console.WriteLine($"Sold: {quantity}");

    if (stock <= reorderLevel && !reorderPending)
    {
        reorderPending = true;
        Console.WriteLine("Coffee reorder placed.");
    }
    else if (stock <= reorderLevel && reorderPending)
    {
        Console.WriteLine("Coffee reorder has been placed.");
    }

    DisplayStatus();
}

void ReceiveCoffee(int quantity)
{
    if (quantity <= 0)
    {
        Console.WriteLine("Delivery rejected.\n");
        return;
    }

    stock += quantity;
    reorderPending = false;

    Console.WriteLine($"Received: {quantity}");

    DisplayStatus();
}

void DisplayStatus()
{
    Console.WriteLine($"Stock: {stock}");
    Console.WriteLine($"Reorder pending: {reorderPending}");
    Console.WriteLine();
}