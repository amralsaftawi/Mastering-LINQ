using LinqMasterProject.Data;
using LinqMasterProject.Models;

namespace LinqMasterProject.Scenarios;

public static class GenerationExamples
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
    // Generate numbers from 1 to 10.
    private static void Example01()
    {
        Console.WriteLine("========== Example 01 ==========");

        var numbers = Enumerable.Range(1, 10);

        foreach (var number in numbers)
        {
            Console.WriteLine(number);
        }

        Console.WriteLine();
    }

    // Query:
    // Generate even numbers from 2 to 20.
    private static void Example02()
    {
        Console.WriteLine("========== Example 02 ==========");

        var evenNumbers = Enumerable.Range(1, 10)
            .Select(n => n * 2);

        foreach (var number in evenNumbers)
        {
            Console.WriteLine(number);
        }

        Console.WriteLine();
    }

    // Query:
    // Repeat the string "LINQ" five times.
    private static void Example03()
    {
        Console.WriteLine("========== Example 03 ==========");

        var words = Enumerable.Repeat("LINQ", 5);

        foreach (var word in words)
        {
            Console.WriteLine(word);
        }

        Console.WriteLine();
    }

    // Query:
    // Repeat the number 100 three times.
    private static void Example04()
    {
        Console.WriteLine("========== Example 04 ==========");

        var numbers = Enumerable.Repeat(100, 3);

        foreach (var number in numbers)
        {
            Console.WriteLine(number);
        }

        Console.WriteLine();
    }

    // Query:
    // Create an empty sequence of products.
    private static void Example05()
    {
        Console.WriteLine("========== Example 05 ==========");

        var products = Enumerable.Empty<Product>();

        Console.WriteLine($"Count: {products.Count()}");
        Console.WriteLine();
    }

    // Query:
    // Return a default value when the sequence is empty.
    private static void Example06()
    {
        Console.WriteLine("========== Example 06 ==========");

        var products = Enumerable.Empty<Product>()
            .DefaultIfEmpty();

        foreach (var product in products)
        {
            Console.WriteLine(product == null
                ? "Default value (null)"
                : product.Name);
        }

        Console.WriteLine();
    }

    // Query:
    // Return a custom default product when the sequence is empty.
    private static void Example07()
    {
        Console.WriteLine("========== Example 07 ==========");

        var defaultProduct = new Product
        {
            Id = Guid.NewGuid(),
            Name = "No Products Found",
            Price = 0,
            Stock = 0
        };

        var products = Enumerable.Empty<Product>()
            .DefaultIfEmpty(defaultProduct);

        foreach (var product in products)
        {
            Console.WriteLine(product.Name);
        }

        Console.WriteLine();
    }

    // Business Requirement:
    // Generate product IDs from 1001 to 1010.
    private static void Example08()
    {
        Console.WriteLine("========== Example 08 ==========");

        var ids = Enumerable.Range(1001, 10);

        foreach (var id in ids)
        {
            Console.WriteLine(id);
        }

        Console.WriteLine();
    }

    // Business Requirement:
    // Create five placeholder categories.
    private static void Example09()
    {
        Console.WriteLine("========== Example 09 ==========");

        var placeholders = Enumerable.Repeat("Coming Soon", 5);

        int index = 1;

        foreach (var item in placeholders)
        {
            Console.WriteLine($"Category {index++}: {item}");
        }

        Console.WriteLine();
    }

    // Business Requirement:
    // Display available products. If there are none, display a default product.
    private static void Example10()
    {
        Console.WriteLine("========== Example 10 ==========");

        var defaultProduct = new Product
        {
            Id = Guid.NewGuid(),
            Name = "No Products Available",
            Price = 0,
            Stock = 0
        };

        var products = FakeRepository.Products
            .Where(p => p.Stock > 10000)   // Intentionally returns no data
            .OrderBy(p => p.Price)
            .DefaultIfEmpty(defaultProduct);

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C}");
        }

        Console.WriteLine();
    }
}