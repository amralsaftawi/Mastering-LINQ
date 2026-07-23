using LinqMasterProject.Data;

namespace LinqMasterProject.Scenarios;

public static class ProjectionExamples
{
    public static void Run()
    {
        Example01();
        Example02();
        Example03();
        Example04();
        Example05();
        Example06();
        Example07();
        Example08();
        Example09();
        Example10();
    }

    // Query:
    // Get the names of all products.
    private static void Example01()
    {
        Console.WriteLine("========== Example 01 ==========");

        var productNames = FakeRepository.Products
            .Select(p => p.Name);

        foreach (var name in productNames)
        {
            Console.WriteLine(name);
        }

        Console.WriteLine();
    }

    // Query:
    // Get the names and prices of all products.
    private static void Example02()
    {
        Console.WriteLine("========== Example 02 ==========");

        var products = FakeRepository.Products
            .Select(p => new
            {
                p.Name,
                p.Price
            });

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Get the full names of all customers.
    private static void Example03()
    {
        Console.WriteLine("========== Example 03 ==========");

        var customers = FakeRepository.Customers
            .Select(c => $"{c.FirstName} {c.LastName}");

        foreach (var customer in customers)
        {
            Console.WriteLine(customer);
        }

        Console.WriteLine();
    }

    // Query:
    // Get product names with a 10% discount applied.
    private static void Example04()
    {
        Console.WriteLine("========== Example 04 ==========");

        var products = FakeRepository.Products
            .Select(p => new
            {
                p.Name,
                OriginalPrice = p.Price,
                DiscountPrice = p.Price * 0.90m
            });

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} | {product.OriginalPrice:C} -> {product.DiscountPrice:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Get each product with its index.
    private static void Example05()
    {
        Console.WriteLine("========== Example 05 ==========");

        var products = FakeRepository.Products
            .Select((product, index) => new
            {
                Index = index + 1,
                product.Name
            });

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Index}. {product.Name}");
        }

        Console.WriteLine();
    }

    // Query:
    // Get all order items from all orders.
    private static void Example06()
    {
        Console.WriteLine("========== Example 06 ==========");

        var orderItems = FakeRepository.Orders
            .SelectMany(o => o.Items);

        foreach (var item in orderItems)
        {
            Console.WriteLine($"{item.ProductId} - Qty: {item.Quantity}");
        }

        Console.WriteLine();
    }

    // Query:
    // Get all purchased product IDs.
    private static void Example07()
    {
        Console.WriteLine("========== Example 07 ==========");

        var productIds = FakeRepository.Orders
            .SelectMany(o => o.Items)
            .Select(i => i.ProductId);

        foreach (var id in productIds)
        {
            Console.WriteLine(id);
        }

        Console.WriteLine();
    }

    // Query:
    // Get all ordered quantities.
    private static void Example08()
    {
        Console.WriteLine("========== Example 08 ==========");

        var quantities = FakeRepository.Orders
            .SelectMany(o => o.Items)
            .Select(i => i.Quantity);

        foreach (var quantity in quantities)
        {
            Console.WriteLine(quantity);
        }

        Console.WriteLine();
    }

    // Query:
    // Combine customer names with their countries.
    private static void Example09()
    {
        Console.WriteLine("========== Example 09 ==========");

        var names = FakeRepository.Customers
            .Select(c => $"{c.FirstName} {c.LastName}");

        var countries = FakeRepository.Customers
            .Select(c => c.Country);

        var result = names.Zip(countries);

        foreach (var item in result)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    // Query:
    // Combine product names with their prices.
    private static void Example10()
    {
        Console.WriteLine("========== Example 10 ==========");

        var names = FakeRepository.Products
            .Select(p => p.Name);

        var prices = FakeRepository.Products
            .Select(p => p.Price);

        var result = names.Zip(prices,
            (name, price) => $"{name} - {price:C}");

        foreach (var item in result)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }
}