using System;
using System.Collections.Generic;

Console.WriteLine("AI Code Evaluation - Challenge 9\n");

List<Order> orders = new List<Order>
{
    new Order("Mike", 25.00m),
    new Order("Sarah", 40.00m),
    new Order("Mike", 15.00m),
    new Order("Chris", 30.00m),
    new Order("sarah", 20.00m),
    new Order("Chris", -10.00m),
    new Order("MIKE", 10.00m),
    new Order("David", 10.00m),
    new Order("Jason", 0.00m),
    new Order("Mike", 0.00m),
    new Order("Sarah", -15.00m)
};

Dictionary<string, decimal> totals =
    new Dictionary<string, decimal>(
        StringComparer.OrdinalIgnoreCase);

foreach (Order order in orders)
{
    if (order.Amount <= 0)
    {
        continue;
    }

    if (totals.ContainsKey(order.Customer))
    {
        totals[order.Customer] += order.Amount;
    }
    else
    {
        totals.Add(order.Customer, order.Amount);
    }
}

Console.WriteLine("Customer Order Summary:");

foreach (var customer in totals)
{
    Console.WriteLine(
        $"{customer.Key}: ${customer.Value:F2}");
}

class Order
{
    public string Customer { get; set; }
    public decimal Amount { get; set; }

    public Order(string customer, decimal amount)
    {
        Customer = customer;
        Amount = amount;
    }
}