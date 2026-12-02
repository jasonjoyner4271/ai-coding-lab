using System;
using System.Collections.Generic;

Console.WriteLine("AI Code Evaluation - Challenge 6");

Dictionary<int, decimal> orders = new()
{
    { 1001, 54.95m },
    { 1002, 64.95m },
    { 1003, 39.95m },
    { 1004, 164.95m }
};

int orderId = 1001;

decimal total = GetOrderTotal(orders, orderId);

Console.WriteLine($"Order {orderId}: {total:C2}");

static decimal GetOrderTotal(
    Dictionary<int, decimal> orders,
    int orderId)
{
    decimal total = 0;
    if (!orders.ContainsKey(orderId))
    {
        System.Console.WriteLine("The order number does not exist in the list. Please try again.");
    }
    else
    {
        total = orders[orderId];
    }
    return total;
}