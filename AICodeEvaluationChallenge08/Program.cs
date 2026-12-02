using System;

Console.WriteLine("AI Code Evaluation - Challenge 8");

Product strapLok = new Product("Strap Lok", 10);
Product innerLok = new Product("Inner Lok 8", 5);

Console.WriteLine("\nInitial Inventory:");
strapLok.Display();
innerLok.Display();

strapLok.AddStock(3);

Console.WriteLine("\nAfter Restocking Strap Lok:");
strapLok.Display();
innerLok.Display();

innerLok.AddStock(2);

Console.WriteLine("\nAfter Restocking Inner Lok 8:");
strapLok.Display();
innerLok.Display();

Product trimLok = new Product("Trim Lok", 20);

Console.WriteLine("\nAfter Adding Trim Lok:");
strapLok.Display();
innerLok.Display();
trimLok.Display();

class Product
{
    public string Name { get; set; }

    private int quantity;

    public Product(string name, int initialQuantity)
    {
        Name = name;
        quantity = initialQuantity;
    }

    public void AddStock(int amount)
    {
        quantity += amount;
    }

    public void Display()
    {
        Console.WriteLine($"{Name}: {quantity}");
    }
}