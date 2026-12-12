using System;
using System.Collections.Generic;
using System.Linq;

public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public bool IsDelivered { get; set; }
}

class Program
{
    static void Main()
    {
        List<Order> orders = new()
        {
            new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
            new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
            new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
            new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
            new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
            new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
        };

        // 1. Delivered orders
        var deliveredOrders = orders
            .Where(order => order.IsDelivered)
            .Select(order => new { order.OrderId, order.CustomerName, order.TotalAmount });

        Console.WriteLine("DELIVERED ORDERS");
        deliveredOrders.ToList().ForEach(order =>
            Console.WriteLine($"{order.OrderId} | {order.CustomerName} | {order.TotalAmount:C}"));

        // 2. Orders that are still pending delivery
        var pendingOrders = orders.Where(order => !order.IsDelivered);
        Console.WriteLine("\nPENDING ORDERS");
        pendingOrders.ToList().ForEach(order =>
            Console.WriteLine($"{order.OrderId} | {order.CustomerName} | {order.TotalAmount:C}"));

        // 3. All Electronics orders, sorted from highest to lowest amount
        var electronicsOrders = orders
            .Where(order => order.Category == "Electronics")
            .OrderByDescending(order => order.TotalAmount);
        Console.WriteLine("\nELECTRONICS ORDERS (HIGH TO LOW)");
        electronicsOrders.ToList().ForEach(order =>
            Console.WriteLine($"{order.CustomerName} | {order.TotalAmount:C}"));

        // 4. Total sales value across all orders
        decimal totalSales = orders.Sum(order => order.TotalAmount);
        Console.WriteLine($"\nTOTAL SALES: {totalSales:C}");

        // 5. Category-wise order count and sales amount
        var categorySummary = orders
            .GroupBy(order => order.Category)
            .Select(group => new
            {
                Category = group.Key,
                OrderCount = group.Count(),
                Sales = group.Sum(order => order.TotalAmount)
            });

        Console.WriteLine("\nCATEGORY SUMMARY");
        categorySummary.ToList().ForEach(item =>
            Console.WriteLine($"{item.Category} | Orders: {item.OrderCount} | Sales: {item.Sales:C}"));

        // 6. Highest-value order
        var highestOrder = orders.OrderByDescending(order => order.TotalAmount).FirstOrDefault();
        Console.WriteLine($"\nHIGHEST ORDER: {highestOrder?.OrderId} | {highestOrder?.CustomerName} | {highestOrder?.TotalAmount:C}");
    }
}
