using LinqMasterProject.Data;

namespace LinqMasterProject.Scenarios;

public static class AggregateExamples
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
        Example11();
        Example12();
        Example13();
        Example14();
        Example15();
        Example16();
        Example17();
        Example18();
        Example19();
        Example20();
        Example21();
        Example22();
        Example23();
        Example24();
        Example25();
    }

    // Query:
    // Count all products.
    private static void Example01()
    {
        Console.WriteLine("========== Example 01 ==========");

        // LINQ Query
        var totalProducts = FakeRepository.Products.Count();

        // Print Results
        Console.WriteLine($"Total products: {totalProducts}");

        Console.WriteLine();
    }

    // Query:
    // Count all products that are currently out of stock.
    private static void Example02()
    {
        Console.WriteLine("========== Example 02 ==========");

        // LINQ Query
        var outOfStockProducts = FakeRepository.Products
            .Where(product => product.Stock == 0)
            .Count();

        // Print Results
        Console.WriteLine($"Out-of-stock products: {outOfStockProducts}");

        Console.WriteLine();
    }

    // Query:
    // Count all premium customers.
    private static void Example03()
    {
        Console.WriteLine("========== Example 03 ==========");

        // LINQ Query
        var premiumCustomers = FakeRepository.Customers
            .Where(customer => customer.IsPremium)
            .Count();

        // Print Results
        Console.WriteLine($"Premium customers: {premiumCustomers}");

        Console.WriteLine();
    }

    // Query:
    // Count all delivered orders.
    private static void Example04()
    {
        Console.WriteLine("========== Example 04 ==========");

        // LINQ Query
        var deliveredOrders = FakeRepository.Orders
            .Where(order => order.Status == "Delivered")
            .Count();

        // Print Results
        Console.WriteLine($"Delivered orders: {deliveredOrders}");

        Console.WriteLine();
    }

    // Query:
    // Count all reviews using LongCount().
    private static void Example05()
    {
        Console.WriteLine("========== Example 05 ==========");

        // LINQ Query
        var reviewCount = FakeRepository.Reviews.LongCount();

        // Print Results
        Console.WriteLine($"Review count: {reviewCount}");

        Console.WriteLine();
    }

    // Query:
    // Count all products currently in stock using LongCount().
    private static void Example06()
    {
        Console.WriteLine("========== Example 06 ==========");

        // LINQ Query
        var inStockProducts = FakeRepository.Products
            .Where(product => product.Stock > 0)
            .LongCount();

        // Print Results
        Console.WriteLine($"In-stock products: {inStockProducts}");

        Console.WriteLine();
    }

    // Query:
    // Calculate the total value of all products.
    private static void Example07()
    {
        Console.WriteLine("========== Example 07 ==========");

        // LINQ Query
        var totalProductValue = FakeRepository.Products
            .Select(product => product.Price)
            .Sum();

        // Print Results
        Console.WriteLine($"Total product value: {totalProductValue:C}");

        Console.WriteLine();
    }

    // Query:
    // Calculate the total inventory quantity.
    private static void Example08()
    {
        Console.WriteLine("========== Example 08 ==========");

        // LINQ Query
        var totalInventoryQuantity = FakeRepository.Products
            .Select(product => product.Stock)
            .Sum();

        // Print Results
        Console.WriteLine($"Total inventory quantity: {totalInventoryQuantity}");

        Console.WriteLine();
    }

    // Query:
    // Calculate the total sales amount.
    private static void Example09()
    {
        Console.WriteLine("========== Example 09 ==========");

        // LINQ Query
        var totalSalesAmount = FakeRepository.Orders
            .Select(order => order.TotalAmount)
            .Sum();

        // Print Results
        Console.WriteLine($"Total sales amount: {totalSalesAmount:C}");

        Console.WriteLine();
    }

    // Query:
    // Calculate the total review ratings.
    private static void Example10()
    {
        Console.WriteLine("========== Example 10 ==========");

        // LINQ Query
        var totalReviewRatings = FakeRepository.Reviews
            .Select(review => review.Rating)
            .Sum();

        // Print Results
        Console.WriteLine($"Total review ratings: {totalReviewRatings}");

        Console.WriteLine();
    }

    // Query:
    // Calculate the average product price.
    private static void Example11()
    {
        Console.WriteLine("========== Example 11 ==========");

        // LINQ Query
        var averageProductPrice = FakeRepository.Products
            .Select(product => product.Price)
            .Average();

        // Print Results
        Console.WriteLine($"Average product price: {averageProductPrice:C}");

        Console.WriteLine();
    }

    // Query:
    // Calculate the average review rating.
    private static void Example12()
    {
        Console.WriteLine("========== Example 12 ==========");

        // LINQ Query
        var averageReviewRating = FakeRepository.Reviews
            .Select(review => review.Rating)
            .Average();

        // Print Results
        Console.WriteLine($"Average review rating: {averageReviewRating:F1}");

        Console.WriteLine();
    }

    // Query:
    // Calculate the average order total.
    private static void Example13()
    {
        Console.WriteLine("========== Example 13 ==========");

        // LINQ Query
        var averageOrderTotal = FakeRepository.Orders
            .Select(order => order.TotalAmount)
            .Average();

        // Print Results
        Console.WriteLine($"Average order total: {averageOrderTotal:C}");

        Console.WriteLine();
    }

    // Query:
    // Find the cheapest product price.
    private static void Example14()
    {
        Console.WriteLine("========== Example 14 ==========");

        // LINQ Query
        var cheapestProductPrice = FakeRepository.Products
            .Select(product => product.Price)
            .Min();

        // Print Results
        Console.WriteLine($"Cheapest product price: {cheapestProductPrice:C}");

        Console.WriteLine();
    }

    // Query:
    // Find the lowest review rating.
    private static void Example15()
    {
        Console.WriteLine("========== Example 15 ==========");

        // LINQ Query
        var lowestReviewRating = FakeRepository.Reviews
            .Select(review => review.Rating)
            .Min();

        // Print Results
        Console.WriteLine($"Lowest review rating: {lowestReviewRating}");

        Console.WriteLine();
    }

    // Query:
    // Find the smallest order total.
    private static void Example16()
    {
        Console.WriteLine("========== Example 16 ==========");

        // LINQ Query
        var smallestOrderTotal = FakeRepository.Orders
            .Select(order => order.TotalAmount)
            .Min();

        // Print Results
        Console.WriteLine($"Smallest order total: {smallestOrderTotal:C}");

        Console.WriteLine();
    }

    // Query:
    // Find the most expensive product price.
    private static void Example17()
    {
        Console.WriteLine("========== Example 17 ==========");

        // LINQ Query
        var mostExpensiveProductPrice = FakeRepository.Products
            .Select(product => product.Price)
            .Max();

        // Print Results
        Console.WriteLine($"Most expensive product price: {mostExpensiveProductPrice:C}");

        Console.WriteLine();
    }

    // Query:
    // Find the highest review rating.
    private static void Example18()
    {
        Console.WriteLine("========== Example 18 ==========");

        // LINQ Query
        var highestReviewRating = FakeRepository.Reviews
            .Select(review => review.Rating)
            .Max();

        // Print Results
        Console.WriteLine($"Highest review rating: {highestReviewRating}");

        Console.WriteLine();
    }

    // Query:
    // Find the largest order total.
    private static void Example19()
    {
        Console.WriteLine("========== Example 19 ==========");

        // LINQ Query
        var largestOrderTotal = FakeRepository.Orders
            .Select(order => order.TotalAmount)
            .Max();

        // Print Results
        Console.WriteLine($"Largest order total: {largestOrderTotal:C}");

        Console.WriteLine();
    }

    // Query:
    // Calculate the sum of a sequence of integers using Aggregate() instead of Sum().
    private static void Example20()
    {
        Console.WriteLine("========== Example 20 ==========");

        // LINQ Query
        var numbers = new[] { 5, 10, 15, 20 };
        var total = numbers.Aggregate(0, (runningTotal, currentValue) => runningTotal + currentValue);

        // Print Results
        Console.WriteLine($"Aggregate sum: {total}");

        Console.WriteLine();
    }

    // Query:
    // Calculate the product of a sequence of integers using Aggregate().
    private static void Example21()
    {
        Console.WriteLine("========== Example 21 ==========");

        // LINQ Query
        var numbers = new[] { 2, 3, 4, 5 };
        var product = numbers.Aggregate(1, (runningProduct, currentValue) => runningProduct * currentValue);

        // Print Results
        Console.WriteLine($"Aggregate product: {product}");

        Console.WriteLine();
    }

    // Query:
    // Concatenate all category names into a single string separated by commas.
    private static void Example22()
    {
        Console.WriteLine("========== Example 22 ==========");

        // LINQ Query
        var categoryList = FakeRepository.Categories
            .Select(category => category.Name)
            .Aggregate((current, next) => current + ", " + next);

        // Print Results
        Console.WriteLine($"Category list: {categoryList}");

        Console.WriteLine();
    }

    // Query:
    // Calculate the total value of all products manually using Aggregate().
    private static void Example23()
    {
        Console.WriteLine("========== Example 23 ==========");

        // LINQ Query
        var totalProductValue = FakeRepository.Products
            .Select(product => product.Price)
            .Aggregate(0m, (runningTotal, currentPrice) => runningTotal + currentPrice);

        // Print Results
        Console.WriteLine($"Manual total product value: {totalProductValue:C}");

        Console.WriteLine();
    }

    // Query:
    // Create a comma-separated list of premium customer full names using Aggregate().
    private static void Example24()
    {
        Console.WriteLine("========== Example 24 ==========");

        // LINQ Query
        var premiumCustomerNames = FakeRepository.Customers
            .Where(customer => customer.IsPremium)
            .Select(customer => $"{customer.FirstName} {customer.LastName}")
            .Aggregate((current, next) => current + ", " + next);

        // Print Results
        Console.WriteLine($"Premium customer names: {premiumCustomerNames}");

        Console.WriteLine();
    }

    // Query:
    // Generate a formatted sales report that contains the total number of orders and the total sales amount using Aggregate().
    private static void Example25()
    {
        Console.WriteLine("========== Example 25 ==========");

        // LINQ Query
        var salesReport = FakeRepository.Orders
            .Select(order => order.TotalAmount)
            .Aggregate(
                new { TotalOrders = 0, TotalSales = 0m },
                (runningSummary, currentAmount) => new
                {
                    TotalOrders = runningSummary.TotalOrders + 1,
                    TotalSales = runningSummary.TotalSales + currentAmount
                },
                summary => $"Orders: {summary.TotalOrders}, Total Sales: {summary.TotalSales:C}");

        // Print Results
        Console.WriteLine(salesReport);

        Console.WriteLine();
    }
}
