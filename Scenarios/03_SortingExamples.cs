using LinqMasterProject.Data;

namespace LinqMasterProject.Scenarios;

public static class SortingExamples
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
    // Sort all products by price in ascending order.
    private static void Example01()
    {
        Console.WriteLine("========== Example 01 ==========");

        var products = FakeRepository.Products
            .OrderBy(p => p.Price);

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Sort all products by price in descending order.
    private static void Example02()
    {
        Console.WriteLine("========== Example 02 ==========");

        var products = FakeRepository.Products
            .OrderByDescending(p => p.Price);

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Sort all customers alphabetically by first name.
    private static void Example03()
    {
        Console.WriteLine("========== Example 03 ==========");

        var customers = FakeRepository.Customers
            .OrderBy(c => c.FirstName);

        foreach (var customer in customers)
        {
            Console.WriteLine($"{customer.FirstName} {customer.LastName}");
        }

        Console.WriteLine();
    }

    // Query:
    // Sort all customers by age from oldest to youngest.
    private static void Example04()
    {
        Console.WriteLine("========== Example 04 ==========");

        var customers = FakeRepository.Customers
            .OrderByDescending(c => c.Age);

        foreach (var customer in customers)
        {
            Console.WriteLine($"{customer.FirstName} ({customer.Age})");
        }

        Console.WriteLine();
    }

    // Query:
    // Sort all orders by order date.
    private static void Example05()
    {
        Console.WriteLine("========== Example 05 ==========");

        var orders = FakeRepository.Orders
            .OrderBy(o => o.OrderDate);

        foreach (var order in orders)
        {
            Console.WriteLine($"{order.OrderDate:d} - {order.Status}");
        }

        Console.WriteLine();
    }

    // Query:
    // Sort all reviews by rating from highest to lowest.
    private static void Example06()
    {
        Console.WriteLine("========== Example 06 ==========");

        var reviews = FakeRepository.Reviews
            .OrderByDescending(r => r.Rating);

        foreach (var review in reviews)
        {
            Console.WriteLine($"{review.Rating} - {review.Comment}");
        }

        Console.WriteLine();
    }

    // Query:
    // Sort products by category, then by price.
    private static void Example07()
    {
        Console.WriteLine("========== Example 07 ==========");

        var products = FakeRepository.Products
            .OrderBy(p => p.CategoryId)
            .ThenBy(p => p.Price);

        foreach (var product in products)
        {
            Console.WriteLine($"{product.CategoryId} - {product.Name} - {product.Price:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Sort customers by country, then by age from oldest to youngest.
    private static void Example08()
    {
        Console.WriteLine("========== Example 08 ==========");

        var customers = FakeRepository.Customers
            .OrderBy(c => c.Country)
            .ThenByDescending(c => c.Age);

        foreach (var customer in customers)
        {
            Console.WriteLine($"{customer.Country} - {customer.FirstName} ({customer.Age})");
        }

        Console.WriteLine();
    }

    // Query:
    // Sort orders by status, then by total amount in descending order.
    private static void Example09()
    {
        Console.WriteLine("========== Example 09 ==========");

        var orders = FakeRepository.Orders
            .OrderBy(o => o.Status)
            .ThenByDescending(o => o.TotalAmount);

        foreach (var order in orders)
        {
            Console.WriteLine($"{order.Status} - {order.TotalAmount:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Reverse the order of all categories.
    private static void Example10()
    {
        Console.WriteLine("========== Example 10 ==========");

       var categories = FakeRepository.Categories
    .AsEnumerable()
    .Reverse();

    foreach (var category in categories)
    {
    Console.WriteLine(category.Name);
    }
    }
}