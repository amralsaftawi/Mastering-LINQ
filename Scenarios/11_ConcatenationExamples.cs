using LinqMasterProject.Data;

namespace LinqMasterProject.Scenarios;

public static class ConcatenationExamples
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
    // Concatenate two integer sequences.
    private static void Example01()
    {
        Console.WriteLine("========== Example 01 ==========");

        var first = new[] { 1, 2, 3 };
        var second = new[] { 4, 5, 6 };

        var result = first.Concat(second);

        foreach (var number in result)
            Console.WriteLine(number);

        Console.WriteLine();
    }

    // Query:
    // Concatenate two string sequences.
    private static void Example02()
    {
        Console.WriteLine("========== Example 02 ==========");

        var first = new[] { "A", "B", "C" };
        var second = new[] { "D", "E", "F" };

        var result = first.Concat(second);

        foreach (var item in result)
            Console.WriteLine(item);

        Console.WriteLine();
    }

    // Query:
    // Concatenate available products with out-of-stock products.
    private static void Example03()
    {
        Console.WriteLine("========== Example 03 ==========");

        var available = FakeRepository.Products
            .Where(p => p.Stock > 0);

        var outOfStock = FakeRepository.Products
            .Where(p => p.Stock == 0);

        var result = available.Concat(outOfStock);

        foreach (var product in result)
            Console.WriteLine($"{product.Name} ({product.Stock})");

        Console.WriteLine();
    }

    // Query:
    // Concatenate premium customers with non-premium customers.
    private static void Example04()
    {
        Console.WriteLine("========== Example 04 ==========");

        var premium = FakeRepository.Customers
            .Where(c => c.IsPremium);

        var regular = FakeRepository.Customers
            .Where(c => !c.IsPremium);

        var result = premium.Concat(regular);

        foreach (var customer in result)
            Console.WriteLine($"{customer.FirstName} - Premium: {customer.IsPremium}");

        Console.WriteLine();
    }

    // Query:
    // Concatenate delivered orders with shipped orders.
    private static void Example05()
    {
        Console.WriteLine("========== Example 05 ==========");

        var delivered = FakeRepository.Orders
            .Where(o => o.Status == "Delivered");

        var shipped = FakeRepository.Orders
            .Where(o => o.Status == "Shipped");

        var result = delivered.Concat(shipped);

        foreach (var order in result)
            Console.WriteLine($"{order.Id} - {order.Status}");

        Console.WriteLine();
    }

    // Query:
    // Concatenate all product names with all category names.
    private static void Example06()
    {
        Console.WriteLine("========== Example 06 ==========");

        var productNames = FakeRepository.Products
            .Select(p => p.Name);

        var categoryNames = FakeRepository.Categories
            .Select(c => c.Name);

        var result = productNames.Concat(categoryNames);

        foreach (var name in result)
            Console.WriteLine(name);

        Console.WriteLine();
    }

    // Query:
    // Concatenate high-rated reviews with low-rated reviews.
    private static void Example07()
    {
        Console.WriteLine("========== Example 07 ==========");

        var highRatings = FakeRepository.Reviews
            .Where(r => r.Rating >= 4);

        var lowRatings = FakeRepository.Reviews
            .Where(r => r.Rating <= 2);

        var result = highRatings.Concat(lowRatings);

        foreach (var review in result)
            Console.WriteLine($"{review.Rating} - {review.Comment}");

        Console.WriteLine();
    }

    // Query:
    // Concatenate two sequences that contain duplicate values.
    private static void Example08()
    {
        Console.WriteLine("========== Example 08 ==========");

        var first = new[] { 1, 2, 3 };
        var second = new[] { 3, 4, 5 };

        var result = first.Concat(second);

        foreach (var number in result)
            Console.WriteLine(number);

        Console.WriteLine();
    }

    // Query:
    // Concatenate an empty sequence with products.
    private static void Example09()
    {
        Console.WriteLine("========== Example 09 ==========");

        var empty = Enumerable.Empty<string>();

        var names = FakeRepository.Products
            .Select(p => p.Name);

        var result = empty.Concat(names);

        foreach (var name in result)
            Console.WriteLine(name);

        Console.WriteLine();
    }

    // Query:
    // Concatenate three different sequences.
    private static void Example10()
    {
        Console.WriteLine("========== Example 10 ==========");

        var first = new[] { 1, 2 };
        var second = new[] { 3, 4 };
        var third = new[] { 5, 6 };

        var result = first
            .Concat(second)
            .Concat(third);

        foreach (var number in result)
            Console.WriteLine(number);

        Console.WriteLine();
    }
}