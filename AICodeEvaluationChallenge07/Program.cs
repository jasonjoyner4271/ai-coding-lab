using System;
using System.Collections.Generic;

Console.WriteLine("AI Code Evaluation - Challenge 7");

List<Product> products = new()
{
    new Product("Strap Lok", true),
    new Product("Legacy Brace A", false),
    new Product("Inner Lok 8", false),
    new Product("Legacy Brace B", false),
    new Product("Trim Lok", true)
};

RemoveDiscontinued(products);

Console.WriteLine("\nActive Products:");

foreach (Product product in products)
{
    Console.WriteLine(product.Name);
}

static void RemoveDiscontinued(List<Product> products)
{
    for (int i = products.Count - 1; i >= 0; i--)
    {
        if (!products[i].IsActive)
        {
            products.RemoveAt(i);
        }
    }
}

class Product
{
    public string Name { get; set; }
    public bool IsActive { get; set; }

    public Product(string name, bool isActive)
    {
        Name = name;
        IsActive = isActive;
    }
}