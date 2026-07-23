using LinqMasterProject.Data;

namespace LinqMasterProject.Scenarios;

public static class QuantifierExamples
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
    // Check whether there are any products that are out of stock.
    private static void Example01()
    {
        Console.WriteLine("========== Example 01 ==========");

        bool hasOutOfStockProducts = FakeRepository.Products
            .Any(p => p.Stock == 0);

        Console.WriteLine(hasOutOfStockProducts);
        Console.WriteLine();
    }

    // Query:
    // Check whether there are any premium customers. 
    private static void Example02()
    {
        Console.WriteLine("========== Example 02 ==========");

        bool hasPremiumCustomers = FakeRepository.Customers
            .Any(c => c.IsPremium);

        Console.WriteLine(hasPremiumCustomers);
        Console.WriteLine();
    }

    // Query:
    // Check whether all products are currently in stock.
    private static void Example03()
    {
        Console.WriteLine("========== Example 03 ==========");

        bool allProductsInStock = FakeRepository.Products
            .All(p => p.Stock > 0);

        Console.WriteLine(allProductsInStock);
        Console.WriteLine();
    }

    // Query:
    // Check whether all reviews have a rating greater than or equal to 3.
    private static void Example04()
    {
        Console.WriteLine("========== Example 04 ==========");

        bool allReviewsArePositive = FakeRepository.Reviews
            .All(r => r.Rating >= 3);

        Console.WriteLine(allReviewsArePositive);
        Console.WriteLine();
    }

    // Query:
    // Check whether the category "Electronics" exists.
    private static void Example05()
    {
        Console.WriteLine("========== Example 05 ==========");

        bool exists = FakeRepository.Categories
            .Select(c => c.Name)
            .Contains("Electronics");

        Console.WriteLine(exists);
        Console.WriteLine();
    }

    // Query:
    // Check whether customer "Ahmed Ali" exists.
    private static void Example06()
    {
        Console.WriteLine("========== Example 06 ==========");

        bool exists = FakeRepository.Customers
            .Select(c => $"{c.FirstName} {c.LastName}")
            .Contains("Ahmed Ali");

        Console.WriteLine(exists);
        Console.WriteLine();
    }

    // Business Requirement:
    // Check whether there are any expensive products (price >= $3000) that are available in stock.
    private static void Example07()
    {
        Console.WriteLine("========== Example 07 ==========");

        bool exists = FakeRepository.Products
            .Where(p => p.Stock > 0)
            .Any(p => p.Price >= 3000);

        Console.WriteLine(exists);
        Console.WriteLine();
    }

    // Business Requirement:
    // Check whether all delivered orders have a total amount greater than $100.
    private static void Example08()
    {
        Console.WriteLine("========== Example 08 ==========");

        bool result = FakeRepository.Orders
            .Where(o => o.Status == "Delivered")
            .All(o => o.TotalAmount > 100);

        Console.WriteLine(result);
        Console.WriteLine();
    }

    // Business Requirement:
    // Check whether there are any premium customers from Egypt.
    private static void Example09()
    {
        Console.WriteLine("========== Example 09 ==========");

        bool exists = FakeRepository.Customers
            .Any(c => c.IsPremium && c.Country == "Egypt");

        Console.WriteLine(exists);
        Console.WriteLine();
    }

    // Business Requirement:
    // Check whether the product "iPhone 16 Pro" exists among available products.
    private static void Example10()
    {
        Console.WriteLine("========== Example 10 ==========");

        bool exists = FakeRepository.Products
            .Where(p => p.Stock > 0)
            .Select(p => p.Name)
            .Contains("iPhone 16 Pro");

        Console.WriteLine(exists);
        Console.WriteLine();
    }
}