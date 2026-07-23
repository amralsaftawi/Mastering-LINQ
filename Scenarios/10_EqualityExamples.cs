using LinqMasterProject.Data;

namespace LinqMasterProject.Scenarios;

public static class EqualityExamples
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
    // Check whether two integer sequences are identical.
    private static void Example01()
    {
        Console.WriteLine("========== Example 01 ==========");

        var numbers1 = new[] { 1, 2, 3, 4, 5 };
        var numbers2 = new[] { 1, 2, 3, 4, 5 };

        Console.WriteLine(numbers1.SequenceEqual(numbers2));

        Console.WriteLine();
    }

    // Query:
    // Check whether two integer sequences with different order are identical.
    private static void Example02()
    {
        Console.WriteLine("========== Example 02 ==========");

        var numbers1 = new[] { 1, 2, 3, 4, 5 };
        var numbers2 = new[] { 5, 4, 3, 2, 1 };

        Console.WriteLine(numbers1.SequenceEqual(numbers2));

        Console.WriteLine();
    }

    // Query:
    // Check whether two product name sequences are identical.
    private static void Example03()
    {
        Console.WriteLine("========== Example 03 ==========");

        var first = FakeRepository.Products
            .Take(5)
            .Select(p => p.Name);

        var second = FakeRepository.Products
            .Take(5)
            .Select(p => p.Name);

        Console.WriteLine(first.SequenceEqual(second));

        Console.WriteLine();
    }

    // Query:
    // Check whether two product name sequences are identical after reversing one of them.
    private static void Example04()
    {
        Console.WriteLine("========== Example 04 ==========");

        var first = FakeRepository.Products
            .Take(5)
            .Select(p => p.Name);

        var second = FakeRepository.Products
            .Take(5)
            .Select(p => p.Name)
            .Reverse();

        Console.WriteLine(first.SequenceEqual(second));

        Console.WriteLine();
    }

    // Query:
    // Check whether all customer emails match another customer email sequence.
    private static void Example05()
    {
        Console.WriteLine("========== Example 05 ==========");

        var emails1 = FakeRepository.Customers
            .Select(c => c.Email);

        var emails2 = FakeRepository.Customers
            .Select(c => c.Email);

        Console.WriteLine(emails1.SequenceEqual(emails2));

        Console.WriteLine();
    }

    // Query:
    // Verify that exported product IDs match imported product IDs.
    private static void Example06()
    {
        Console.WriteLine("========== Example 06 ==========");

        var exportedIds = FakeRepository.Products
            .Select(p => p.Id);

        var importedIds = FakeRepository.Products
            .Select(p => p.Id);

        Console.WriteLine(exportedIds.SequenceEqual(importedIds));

        Console.WriteLine();
    }

    // Query:
    // Check whether two order status sequences are identical.
    private static void Example07()
    {
        Console.WriteLine("========== Example 07 ==========");

        var statuses1 = FakeRepository.Orders
            .Select(o => o.Status);

        var statuses2 = FakeRepository.Orders
            .Select(o => o.Status);

        Console.WriteLine(statuses1.SequenceEqual(statuses2));

        Console.WriteLine();
    }

    // Query:
    // Check whether two review rating sequences are identical.
    private static void Example08()
    {
        Console.WriteLine("========== Example 08 ==========");

        var ratings1 = FakeRepository.Reviews
            .Select(r => r.Rating);

        var ratings2 = FakeRepository.Reviews
            .Select(r => r.Rating);

        Console.WriteLine(ratings1.SequenceEqual(ratings2));

        Console.WriteLine();
    }

    // Query:
    // Compare a sequence with a modified copy.
    private static void Example09()
    {
        Console.WriteLine("========== Example 09 ==========");

        var original = new[] { 10, 20, 30, 40 };
        var modified = new[] { 10, 20, 99, 40 };

        Console.WriteLine(original.SequenceEqual(modified));

        Console.WriteLine();
    }

    // Query:
    // Check whether two sorted product name sequences are identical.
    private static void Example10()
    {
        Console.WriteLine("========== Example 10 ==========");

        var first = FakeRepository.Products
            .OrderBy(p => p.Name)
            .Select(p => p.Name);

        var second = FakeRepository.Products
            .OrderBy(p => p.Name)
            .Select(p => p.Name);

        Console.WriteLine(first.SequenceEqual(second));

        Console.WriteLine();
    }
}