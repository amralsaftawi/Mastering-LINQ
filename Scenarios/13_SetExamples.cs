using LinqMasterProject.Data;

namespace LinqMasterProject.Scenarios;

public static class SetExamples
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
    // Combine two integer sequences into one sequence.
    private static void Example01()
    {
        Console.WriteLine("========== Example 01 ==========");

        // LINQ query
        var firstNumbers = new[] { 1, 2, 3, 4 };
        var secondNumbers = new[] { 3, 4, 5, 6 };
        var combinedNumbers = firstNumbers.Union(secondNumbers);

        // Print the result
        foreach (var number in combinedNumbers)
            Console.WriteLine(number);

        Console.WriteLine();
    }

    // Query:
    // Combine two product name lists into one sequence.
    private static void Example02()
    {
        Console.WriteLine("========== Example 02 ==========");

        // LINQ query
        var affordableProducts = FakeRepository.Products
            .Where(product => product.Price < 100)
            .Select(product => product.Name);

        var discountedProducts = FakeRepository.Products
            .Where(product => product.Stock <= 10)
            .Select(product => product.Name);

        var combinedProductNames = affordableProducts.Union(discountedProducts);

        // Print the result
        foreach (var productName in combinedProductNames)
            Console.WriteLine(productName);

        Console.WriteLine();
    }

    // Query:
    // Get all premium and non-premium customers without duplicates.
    private static void Example03()
    {
        Console.WriteLine("========== Example 03 ==========");

        // LINQ query
        var premiumCustomerIds = FakeRepository.Customers
            .Where(customer => customer.IsPremium)
            .Select(customer => customer.Id);

        var regularCustomerIds = FakeRepository.Customers
            .Where(customer => !customer.IsPremium)
            .Select(customer => customer.Id);

        var uniqueCustomerIds = premiumCustomerIds.Union(regularCustomerIds);

        // Print the result
        foreach (var customerId in uniqueCustomerIds)
        {
            var customer = FakeRepository.Customers.First(item => item.Id == customerId);
            Console.WriteLine($"{customer.FirstName} {customer.LastName}");
        }

        Console.WriteLine();
    }

    // Query:
    // Combine delivered orders with shipped orders.
    private static void Example04()
    {
        Console.WriteLine("========== Example 04 ==========");

        // LINQ query
        var deliveredOrderIds = FakeRepository.Orders
            .Where(order => order.Status == "Delivered")
            .Select(order => order.Id);

        var shippedOrderIds = FakeRepository.Orders
            .Where(order => order.Status == "Shipped")
            .Select(order => order.Id);

        var combinedOrderIds = deliveredOrderIds.Union(shippedOrderIds);

        // Print the result
        foreach (var orderId in combinedOrderIds)
        {
            var order = FakeRepository.Orders.First(item => item.Id == orderId);
            Console.WriteLine($"{order.Id} - {order.Status}");
        }

        Console.WriteLine();
    }

    // Query:
    // Combine Electronics product names with Gaming product names.
    private static void Example05()
    {
        Console.WriteLine("========== Example 05 ==========");

        // LINQ query
        var electronicsCategoryId = FakeRepository.Categories
            .First(category => category.Name == "Electronics")
            .Id;

        var gamingCategoryId = FakeRepository.Categories
            .First(category => category.Name == "Gaming")
            .Id;

        var electronicsProductNames = FakeRepository.Products
            .Where(product => product.CategoryId == electronicsCategoryId)
            .Select(product => product.Name);

        var gamingProductNames = FakeRepository.Products
            .Where(product => product.CategoryId == gamingCategoryId)
            .Select(product => product.Name);

        var combinedCategoryProductNames = electronicsProductNames.Union(gamingProductNames);

        // Print the result
        foreach (var productName in combinedCategoryProductNames)
            Console.WriteLine(productName);

        Console.WriteLine();
    }

    // Query:
    // Combine all product names with category names.
    private static void Example06()
    {
        Console.WriteLine("========== Example 06 ==========");

        // LINQ query
        var productNames = FakeRepository.Products
            .Select(product => product.Name);

        var categoryNames = FakeRepository.Categories
            .Select(category => category.Name);

        var combinedNames = productNames.Union(categoryNames);

        // Print the result
        foreach (var name in combinedNames)
            Console.WriteLine(name);

        Console.WriteLine();
    }

    // Query:
    // Combine customer countries with category names.
    private static void Example07()
    {
        Console.WriteLine("========== Example 07 ==========");

        // LINQ query
        var customerCountries = FakeRepository.Customers
            .Select(customer => customer.Country);

        var categoryNames = FakeRepository.Categories
            .Select(category => category.Name);

        var combinedValues = customerCountries.Union(categoryNames);

        // Print the result
        foreach (var value in combinedValues)
            Console.WriteLine(value);

        Console.WriteLine();
    }

    // Query:
    // Combine two sequences containing duplicate values and verify that duplicates are removed.
    private static void Example08()
    {
        Console.WriteLine("========== Example 08 ==========");

        // LINQ query
        var firstValues = new[] { 1, 2, 2, 3 };
        var secondValues = new[] { 3, 3, 4, 5 };
        var uniqueValues = firstValues.Union(secondValues);

        // Print the result
        Console.WriteLine($"Unique values count: {uniqueValues.Count()}");
        foreach (var value in uniqueValues)
            Console.WriteLine(value);

        Console.WriteLine();
    }

    // Query:
    // Find the common numbers between two integer sequences.
    private static void Example09()
    {
        Console.WriteLine("========== Example 09 ==========");

        // LINQ query
        var firstNumbers = new[] { 1, 2, 3, 4 };
        var secondNumbers = new[] { 3, 4, 5, 6 };
        var commonNumbers = firstNumbers.Intersect(secondNumbers);

        // Print the result
        foreach (var number in commonNumbers)
            Console.WriteLine(number);

        Console.WriteLine();
    }

    // Query:
    // Find products that appear in two different product lists.
    private static void Example10()
    {
        Console.WriteLine("========== Example 10 ==========");

        // LINQ query
        var highStockProducts = FakeRepository.Products
            .Where(product => product.Stock > 50)
            .Select(product => product.Name);

        var lowPriceProducts = FakeRepository.Products
            .Where(product => product.Price < 100)
            .Select(product => product.Name);

        var sharedProducts = highStockProducts.Intersect(lowPriceProducts);

        // Print the result
        foreach (var productName in sharedProducts)
            Console.WriteLine(productName);

        Console.WriteLine();
    }

    // Query:
    // Find common customer countries between two customer groups.
    private static void Example11()
    {
        Console.WriteLine("========== Example 11 ==========");

        // LINQ query
        var premiumCustomerCountries = FakeRepository.Customers
            .Where(customer => customer.IsPremium)
            .Select(customer => customer.Country);

        var egyptianCustomerCountries = FakeRepository.Customers
            .Where(customer => customer.Country == "Egypt")
            .Select(customer => customer.Country);

        var commonCountries = premiumCustomerCountries.Intersect(egyptianCustomerCountries);

        // Print the result
        foreach (var country in commonCountries)
            Console.WriteLine(country);

        Console.WriteLine();
    }

    // Query:
    // Find products that are both expensive and out of stock.
    private static void Example12()
    {
        Console.WriteLine("========== Example 12 ==========");

        // LINQ query
        var expensiveProductNames = FakeRepository.Products
            .Where(product => product.Price > 1000)
            .Select(product => product.Name);

        var outOfStockProductNames = FakeRepository.Products
            .Where(product => product.Stock == 0)
            .Select(product => product.Name);

        var matchingProducts = expensiveProductNames.Intersect(outOfStockProductNames);

        // Print the result
        foreach (var productName in matchingProducts)
            Console.WriteLine(productName);

        Console.WriteLine();
    }

    // Query:
    // Find customers who are premium and from Egypt.
    private static void Example13()
    {
        Console.WriteLine("========== Example 13 ==========");

        // LINQ query
        var premiumCustomerIds = FakeRepository.Customers
            .Where(customer => customer.IsPremium)
            .Select(customer => customer.Id);

        var egyptianCustomerIds = FakeRepository.Customers
            .Where(customer => customer.Country == "Egypt")
            .Select(customer => customer.Id);

        var matchingCustomerIds = premiumCustomerIds.Intersect(egyptianCustomerIds);

        // Print the result
        foreach (var customerId in matchingCustomerIds)
        {
            var customer = FakeRepository.Customers.First(item => item.Id == customerId);
            Console.WriteLine($"{customer.FirstName} {customer.LastName}");
        }

        Console.WriteLine();
    }

    // Query:
    // Find orders that are both delivered and have a total amount greater than $1000.
    private static void Example14()
    {
        Console.WriteLine("========== Example 14 ==========");

        // LINQ query
        var deliveredOrderIds = FakeRepository.Orders
            .Where(order => order.Status == "Delivered")
            .Select(order => order.Id);

        var highValueOrderIds = FakeRepository.Orders
            .Where(order => order.TotalAmount > 1000)
            .Select(order => order.Id);

        var matchingOrderIds = deliveredOrderIds.Intersect(highValueOrderIds);

        // Print the result
        foreach (var orderId in matchingOrderIds)
        {
            var order = FakeRepository.Orders.First(item => item.Id == orderId);
            Console.WriteLine($"{order.Id} - {order.Status} - {order.TotalAmount:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Find common review ratings between two review groups.
    private static void Example15()
    {
        Console.WriteLine("========== Example 15 ==========");

        // LINQ query
        var highlyRatedReviews = FakeRepository.Reviews
            .Where(review => review.Rating >= 4)
            .Select(review => review.Rating);

        var evenRatedReviews = FakeRepository.Reviews
            .Where(review => review.Rating % 2 == 0)
            .Select(review => review.Rating);

        var sharedRatings = highlyRatedReviews.Intersect(evenRatedReviews);

        // Print the result
        foreach (var rating in sharedRatings)
            Console.WriteLine(rating);

        Console.WriteLine();
    }

    // Query:
    // Find common category names between two category collections.
    private static void Example16()
    {
        Console.WriteLine("========== Example 16 ==========");

        // LINQ query
        var descriptiveCategoryNames = FakeRepository.Categories
            .Where(category => category.Description.Contains("and"))
            .Select(category => category.Name);

        var longCategoryNames = FakeRepository.Categories
            .Where(category => category.Name.Length > 7)
            .Select(category => category.Name);

        var sharedCategoryNames = descriptiveCategoryNames.Intersect(longCategoryNames);

        // Print the result
        foreach (var categoryName in sharedCategoryNames)
            Console.WriteLine(categoryName);

        Console.WriteLine();
    }

    // Query:
    // Find numbers that exist in the first sequence but not in the second.
    private static void Example17()
    {
        Console.WriteLine("========== Example 17 ==========");

        // LINQ query
        var firstNumbers = new[] { 1, 2, 3, 4 };
        var secondNumbers = new[] { 3, 4, 5, 6 };
        var missingNumbers = firstNumbers.Except(secondNumbers);

        // Print the result
        foreach (var number in missingNumbers)
            Console.WriteLine(number);

        Console.WriteLine();
    }

    // Query:
    // Find products that are available but not expensive.
    private static void Example18()
    {
        Console.WriteLine("========== Example 18 ==========");

        // LINQ query
        var availableProducts = FakeRepository.Products
            .Where(product => product.Stock > 0)
            .Select(product => product.Name);

        var expensiveProducts = FakeRepository.Products
            .Where(product => product.Price > 1000)
            .Select(product => product.Name);

        var budgetProducts = availableProducts.Except(expensiveProducts);

        // Print the result
        foreach (var productName in budgetProducts)
            Console.WriteLine(productName);

        Console.WriteLine();
    }

    // Query:
    // Find customers who are not premium.
    private static void Example19()
    {
        Console.WriteLine("========== Example 19 ==========");

        // LINQ query
        var allCustomerIds = FakeRepository.Customers.Select(customer => customer.Id);
        var premiumCustomerIds = FakeRepository.Customers
            .Where(customer => customer.IsPremium)
            .Select(customer => customer.Id);

        var regularCustomerIds = allCustomerIds.Except(premiumCustomerIds);

        // Print the result
        foreach (var customerId in regularCustomerIds)
        {
            var customer = FakeRepository.Customers.First(item => item.Id == customerId);
            Console.WriteLine($"{customer.FirstName} {customer.LastName}");
        }

        Console.WriteLine();
    }

    // Query:
    // Find orders that are not cancelled.
    private static void Example20()
    {
        Console.WriteLine("========== Example 20 ==========");

        // LINQ query
        var allOrderIds = FakeRepository.Orders.Select(order => order.Id);
        var cancelledOrderIds = FakeRepository.Orders
            .Where(order => order.Status == "Cancelled")
            .Select(order => order.Id);

        var activeOrderIds = allOrderIds.Except(cancelledOrderIds);

        // Print the result
        foreach (var orderId in activeOrderIds)
        {
            var order = FakeRepository.Orders.First(item => item.Id == orderId);
            Console.WriteLine($"{order.Id} - {order.Status}");
        }

        Console.WriteLine();
    }

    // Query:
    // Find product names that are not category names.
    private static void Example21()
    {
        Console.WriteLine("========== Example 21 ==========");

        // LINQ query
        var productNames = FakeRepository.Products.Select(product => product.Name);
        var categoryNames = FakeRepository.Categories.Select(category => category.Name);

        var productOnlyNames = productNames.Except(categoryNames);

        // Print the result
        foreach (var name in productOnlyNames)
            Console.WriteLine(name);

        Console.WriteLine();
    }

    // Query:
    // Find products that have never gone out of stock.
    private static void Example22()
    {
        Console.WriteLine("========== Example 22 ==========");

        // LINQ query
        var allProductNames = FakeRepository.Products.Select(product => product.Name);
        var outOfStockProductNames = FakeRepository.Products
            .Where(product => product.Stock == 0)
            .Select(product => product.Name);

        var inStockProductNames = allProductNames.Except(outOfStockProductNames);

        // Print the result
        foreach (var productName in inStockProductNames)
            Console.WriteLine(productName);

        Console.WriteLine();
    }

    // Query:
    // Find reviews that are not five-star reviews.
    private static void Example23()
    {
        Console.WriteLine("========== Example 23 ==========");

        // LINQ query
        var allReviewIds = FakeRepository.Reviews.Select(review => review.Id);
        var fiveStarReviewIds = FakeRepository.Reviews
            .Where(review => review.Rating == 5)
            .Select(review => review.Id);

        var nonFiveStarReviewIds = allReviewIds.Except(fiveStarReviewIds);

        // Print the result
        foreach (var reviewId in nonFiveStarReviewIds)
        {
            var review = FakeRepository.Reviews.First(item => item.Id == reviewId);
            Console.WriteLine($"{review.Rating} - {review.Comment}");
        }

        Console.WriteLine();
    }

    // Query:
    // Find customers that are not from Egypt.
    private static void Example24()
    {
        Console.WriteLine("========== Example 24 ==========");

        // LINQ query
        var allCustomerIds = FakeRepository.Customers.Select(customer => customer.Id);
        var egyptianCustomerIds = FakeRepository.Customers
            .Where(customer => customer.Country == "Egypt")
            .Select(customer => customer.Id);

        var nonEgyptianCustomerIds = allCustomerIds.Except(egyptianCustomerIds);

        // Print the result
        foreach (var customerId in nonEgyptianCustomerIds)
        {
            var customer = FakeRepository.Customers.First(item => item.Id == customerId);
            Console.WriteLine($"{customer.FirstName} {customer.LastName} - {customer.Country}");
        }

        Console.WriteLine();
    }

    // Query:
    // Find categories that currently have no products.
    private static void Example25()
    {
        Console.WriteLine("========== Example 25 ==========");

        // LINQ query
        var allCategoryIds = FakeRepository.Categories.Select(category => category.Id);
        var usedCategoryIds = FakeRepository.Products.Select(product => product.CategoryId);

        var unusedCategoryIds = allCategoryIds.Except(usedCategoryIds);

        // Print the result
        foreach (var categoryId in unusedCategoryIds)
        {
            var category = FakeRepository.Categories.First(item => item.Id == categoryId);
            Console.WriteLine(category.Name);
        }

        Console.WriteLine();
    }
}
