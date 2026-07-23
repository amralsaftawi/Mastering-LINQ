using LinqMasterProject.Data;

namespace LinqMasterProject.Scenarios;

public static class PartitioningExamples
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
    // Get the first 5 products.
    private static void Example01()
    {
        Console.WriteLine("========== Example 01 ==========");

        var products = FakeRepository.Products
            .Take(5);

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Skip the first 5 products and return the remaining products.
    private static void Example02()
    {
        Console.WriteLine("========== Example 02 ==========");

        var products = FakeRepository.Products
            .Skip(5);

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Get products while their price is less than $500.
    private static void Example03()
    {
        Console.WriteLine("========== Example 03 ==========");

        var products = FakeRepository.Products
            .OrderBy(p => p.Price)
            .TakeWhile(p => p.Price < 500);

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Skip products while their price is less than $500.
    private static void Example04()
    {
        Console.WriteLine("========== Example 04 ==========");

        var products = FakeRepository.Products
            .OrderBy(p => p.Price)
            .SkipWhile(p => p.Price < 500);

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Get the last 5 products.
    private static void Example05()
    {
        Console.WriteLine("========== Example 05 ==========");

        var products = FakeRepository.Products
            .TakeLast(5);

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Skip the last 5 products.
    private static void Example06()
    {
        Console.WriteLine("========== Example 06 ==========");

        var products = FakeRepository.Products
            .SkipLast(5);

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Divide all products into chunks of 5.
    private static void Example07()
    {
        Console.WriteLine("========== Example 07 ==========");

        var chunks = FakeRepository.Products
            .Chunk(5);

        int chunkNumber = 1;

        foreach (var chunk in chunks)
        {
            Console.WriteLine($"Chunk #{chunkNumber++}");

            foreach (var product in chunk)
            {
                Console.WriteLine($"{product.Name} - {product.Price:C}");
            }

            Console.WriteLine();
        }
    }

    // Query:
    // Display page 2 with a page size of 5 products.
    private static void Example08()
    {
        Console.WriteLine("========== Example 08 ==========");

        int pageNumber = 2;
        int pageSize = 5;

        var products = FakeRepository.Products
            .OrderBy(p => p.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C}");
        }

        Console.WriteLine();
    }

    // Business Requirement:
    // Display page 1 of premium customers sorted by age.
    private static void Example09()
    {
        Console.WriteLine("========== Example 09 ==========");

        int pageNumber = 1;
        int pageSize = 5;

        var customers = FakeRepository.Customers
            .Where(c => c.IsPremium)
            .OrderByDescending(c => c.Age)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);

        foreach (var customer in customers)
        {
            Console.WriteLine($"{customer.FirstName} {customer.LastName} ({customer.Age})");
        }

        Console.WriteLine();
    }

    // Business Requirement:
    // Display the first 10 available products sorted by price.
    private static void Example10()
    {
        Console.WriteLine("========== Example 10 ==========");

        var products = FakeRepository.Products
            .Where(p => p.Stock > 0)
            .OrderBy(p => p.Price)
            .Take(10)
            .Select(p => new
            {
                p.Name,
                p.Price,
                p.Stock
            });

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C} - Stock: {product.Stock}");
        }

        Console.WriteLine();
    }
}