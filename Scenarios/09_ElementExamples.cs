using LinqMasterProject.Data;

namespace LinqMasterProject.Scenarios;

public static class ElementExamples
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
    // Get the third product.
    private static void Example01()
    {
        Console.WriteLine("========== Example 01 ==========");

        var product = FakeRepository.Products
            .ElementAt(2);

        Console.WriteLine($"{product.Name} - {product.Price:C}");

        Console.WriteLine();
    }

    // Query:
    // Get the 100th product. If it doesn't exist, return null.
    private static void Example02()
    {
        Console.WriteLine("========== Example 02 ==========");

        var product = FakeRepository.Products
            .ElementAtOrDefault(99);

        Console.WriteLine(product?.Name ?? "Product not found");

        Console.WriteLine();
    }

    // Query:
    // Get the first available product.
    private static void Example03()
    {
        Console.WriteLine("========== Example 03 ==========");

        var product = FakeRepository.Products
            .First(p => p.Stock > 0);

        Console.WriteLine(product.Name);

        Console.WriteLine();
    }

    // Query:
    // Get the first expensive product. If none exists, return null.
    private static void Example04()
    {
        Console.WriteLine("========== Example 04 ==========");

        var product = FakeRepository.Products
            .FirstOrDefault(p => p.Price > 10000);

        Console.WriteLine(product?.Name ?? "No product found");

        Console.WriteLine();
    }

    // Query:
    // Get the last order.
    private static void Example05()
    {
        Console.WriteLine("========== Example 05 ==========");

        var order = FakeRepository.Orders
            .Last();

        Console.WriteLine($"Order #{order.Id}");

        Console.WriteLine();
    }

    // Query:
    // Get the last delivered order.
    private static void Example06()
    {
        Console.WriteLine("========== Example 06 ==========");

        var order = FakeRepository.Orders
            .LastOrDefault(o => o.Status == "Delivered");

        Console.WriteLine(order == null
            ? "No delivered orders."
            : $"Order #{order.Id}");

        Console.WriteLine();
    }

    // Query:
    // Get the customer whose ID is 3.
    private static void Example07()
    {
        Console.WriteLine("========== Example 07 ==========");

        var customer = FakeRepository.Customers
            .Single(c => c.Id == Guid.Parse("00000000-0000-0000-0000-000000000003"));

        Console.WriteLine($"{customer.FirstName} {customer.LastName}");

        Console.WriteLine();
    }

    // Query:
    // Get the premium customer whose ID is 100. If none exists, return null.
    private static void Example08()
    {
        Console.WriteLine("========== Example 08 ==========");

        var customer = FakeRepository.Customers
            .SingleOrDefault(c => c.Id == Guid.Parse("00000000-0000-0000-0000-000000000100") && c.IsPremium);

        Console.WriteLine(customer?.FirstName ?? "Customer not found");

        Console.WriteLine();
    }

    // Business Requirement:
    // Get the cheapest available product.
    private static void Example09()
    {
        Console.WriteLine("========== Example 09 ==========");

        var product = FakeRepository.Products
            .Where(p => p.Stock > 0)
            .OrderBy(p => p.Price)
            .First();

        Console.WriteLine($"{product.Name} - {product.Price:C}");

        Console.WriteLine();
    }

    // Business Requirement:
    // Get the most expensive available product.
    private static void Example10()
    {
        Console.WriteLine("========== Example 10 ==========");

        var product = FakeRepository.Products
            .Where(p => p.Stock > 0)
            .OrderByDescending(p => p.Price)
            .First();

        Console.WriteLine($"{product.Name} - {product.Price:C}");

        Console.WriteLine();
    }
}