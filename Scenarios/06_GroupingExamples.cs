using LinqMasterProject.Data;

namespace LinqMasterProject.Scenarios;

public static class GroupingExamples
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
    // Group products by category.
    private static void Example01()
    {
        Console.WriteLine("========== Example 01 ==========");

        var groups = FakeRepository.Products
            .GroupBy(p => p.CategoryId);

        foreach (var group in groups)
        {
            Console.WriteLine($"Category: {group.Key}");

            foreach (var product in group)
            {
                Console.WriteLine($"  {product.Name}");
            }

            Console.WriteLine();
        }
    }

    // Query:
    // Group customers by country.
    private static void Example02()
    {
        Console.WriteLine("========== Example 02 ==========");

        var groups = FakeRepository.Customers
            .GroupBy(c => c.Country);

        foreach (var group in groups)
        {
            Console.WriteLine(group.Key);

            foreach (var customer in group)
            {
                Console.WriteLine($"  {customer.FirstName} {customer.LastName}");
            }

            Console.WriteLine();
        }
    }

    // Query:
    // Group reviews by rating.
    private static void Example03()
    {
        Console.WriteLine("========== Example 03 ==========");

        var groups = FakeRepository.Reviews
            .GroupBy(r => r.Rating);

        foreach (var group in groups)
        {
            Console.WriteLine($"Rating: {group.Key}");

            foreach (var review in group)
            {
                Console.WriteLine($"  {review.Comment}");
            }

            Console.WriteLine();
        }
    }

    // Query:
    // Group products by price range.
    private static void Example04()
    {
        Console.WriteLine("========== Example 04 ==========");

        var groups = FakeRepository.Products
            .GroupBy(p =>
            {
                if (p.Price < 100)
                    return "Cheap";

                if (p.Price < 1000)
                    return "Medium";

                return "Expensive";
            });

        foreach (var group in groups)
        {
            Console.WriteLine(group.Key);

            foreach (var product in group)
            {
                Console.WriteLine($"  {product.Name} - {product.Price:C}");
            }

            Console.WriteLine();
        }
    }

    // Query:
    // Group customers by country and premium status.
    private static void Example05()
    {
        Console.WriteLine("========== Example 05 ==========");

        var groups = FakeRepository.Customers
            .GroupBy(c => new
            {
                c.Country,
                c.IsPremium
            });

        foreach (var group in groups)
        {
            Console.WriteLine($"{group.Key.Country} | Premium: {group.Key.IsPremium}");

            foreach (var customer in group)
            {
                Console.WriteLine($"  {customer.FirstName} {customer.LastName}");
            }

            Console.WriteLine();
        }
    }

    // Business Requirement:
    // Display the number of products in each category.
    private static void Example06()
    {
        Console.WriteLine("========== Example 06 ==========");

        var result = FakeRepository.Products
            .GroupBy(p => p.CategoryId)
            .Select(g => new
            {
                Category = g.Key,
                Count = g.Count()
            });

        foreach (var item in result)
        {
            Console.WriteLine($"Category {item.Category}: {item.Count} products");
        }

        Console.WriteLine();
    }

    // Business Requirement:
    // Display the average product price for each category.
    private static void Example07()
    {
        Console.WriteLine("========== Example 07 ==========");

        var result = FakeRepository.Products
            .GroupBy(p => p.CategoryId)
            .Select(g => new
            {
                Category = g.Key,
                AveragePrice = g.Average(p => p.Price)
            });

        foreach (var item in result)
        {
            Console.WriteLine($"Category {item.Category}: {item.AveragePrice:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Create a lookup of products by category.
    private static void Example08()
    {
        Console.WriteLine("========== Example 08 ==========");

        var lookup = FakeRepository.Products
            .ToLookup(p => p.CategoryId);

        foreach (var product in lookup)
        {
              var key = product.Key; 
              foreach (var item in product)
              {
                  Console.WriteLine($"Category {key}: {item.Name}");
              } 
        }

        Console.WriteLine();
    }

    // Query:
    // Create a lookup of customers by country.
    private static void Example09()
    {
        Console.WriteLine("========== Example 09 ==========");

        var lookup = FakeRepository.Customers
            .ToLookup(c => c.Country);

        foreach (var customer in lookup["Egypt"])
        {
            Console.WriteLine($"{customer.FirstName} {customer.LastName}");
        }

        Console.WriteLine();
    }

    // Business Requirement:
    // Display available products grouped by category and sorted by category.
    private static void Example10()
    {
        Console.WriteLine("========== Example 10 ==========");

        var groups = FakeRepository.Products
            .Where(p => p.Stock > 0)
            .OrderBy(p => p.CategoryId)
            .GroupBy(p => p.CategoryId);

        foreach (var group in groups)
        {
            Console.WriteLine($"Category {group.Key}");

            foreach (var product in group)
            {
                Console.WriteLine($"  {product.Name} - {product.Stock}");
            }

            Console.WriteLine();
        }
    }
}