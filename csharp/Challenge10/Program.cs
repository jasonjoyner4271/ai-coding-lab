using System;

Console.WriteLine("AI Code Evaluation - Challenge 10\n");

Product product = new Product("Strap Lok", 10, 54.95m);

int[] orders = { 11, 10, 0, -1, 1 };

foreach (int quantity in orders)
{
    Console.WriteLine($"\nRequested quantity: {quantity}");

    if (product.ProcessOrder(quantity))
    {
        Console.WriteLine("Order accepted.");
    }
    else
    {
        Console.WriteLine("Order rejected.");
    }

    product.Display();
}

class Product
{
    public string Name { get; set; }
    public int Stock { get; private set; }
    public decimal Price { get; set; }
    public decimal Revenue { get; private set; }

    public Product(string name, int stock, decimal price)
    {
        Name = name;
        Stock = stock;
        Price = price;
        Revenue = 0;
    }

    public bool ProcessOrder(int quantity)
    {
        if (quantity <= 0)
        {
            return false;
        }

        if (quantity > Stock)
        {
            return false;
        }

        Stock -= quantity;
        Revenue += quantity * Price;

        return true;
    }

    public void Display()
    {
        Console.WriteLine($"Product: {Name}");
        Console.WriteLine($"Stock: {Stock}");
        Console.WriteLine($"Revenue: ${Revenue:F2}");
    }
}