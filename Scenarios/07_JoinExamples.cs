using LinqMasterProject.Data;

namespace LinqMasterProject.Scenarios;

public static class JoinExamples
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
    // Display each product with its category name.
    private static void Example01()
    {
        Console.WriteLine("========== Example 01 ==========");

        var result = FakeRepository.Products
            .Join(
                FakeRepository.Categories,
                product => product.CategoryId,
                category => category.Id,
                (product, category) => new
                {
                    Product = product.Name,
                    Category = category.Name
                });

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Product} -> {item.Category}");
        }

        Console.WriteLine();
    }

    // Query:
    // Display each order with its customer.
    private static void Example02()
    {
        Console.WriteLine("========== Example 02 ==========");

        var result = FakeRepository.Orders
            .Join(
                FakeRepository.Customers,
                order => order.CustomerId,
                customer => customer.Id,
                (order, customer) => new
                {
                    order.Id,
                    Customer = $"{customer.FirstName} {customer.LastName}"
                });

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Id} - {item.Customer}");
        }

        Console.WriteLine();
    }

    // Query:
    // Display available products with their category.
    private static void Example03()
    {
        Console.WriteLine("========== Example 03 ==========");

        var result = FakeRepository.Products
            .Where(p => p.Stock > 0)
            .Join(
                FakeRepository.Categories,
                p => p.CategoryId,
                c => c.Id,
                (p, c) => new
                {
                    p.Name,
                    Category = c.Name,
                    p.Stock
                });

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Name} - {item.Category} - Stock: {item.Stock}");
        }

        Console.WriteLine();
    }

    // Query:
    // Display products sorted by category then product name.
    private static void Example04()
    {
        Console.WriteLine("========== Example 04 ==========");

        var result = FakeRepository.Products
            .Join(
                FakeRepository.Categories,
                p => p.CategoryId,
                c => c.Id,
                (p, c) => new
                {
                    p.Name,
                    Category = c.Name
                })
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Name);

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Category} - {item.Name}");
        }

        Console.WriteLine();
    }

    // Query:
    // Display all reviews with the customer who wrote them.
    private static void Example05()
    {
        Console.WriteLine("========== Example 05 ==========");

        var result = FakeRepository.Reviews
            .Join(
                FakeRepository.Customers,
                review => review.CustomerId,
                customer => customer.Id,
                (review, customer) => new
                {
                    Customer = $"{customer.FirstName} {customer.LastName}",
                    review.Rating,
                    review.Comment
                });

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Customer} ({item.Rating}) - {item.Comment}");
        }

        Console.WriteLine();
    }

    // Business Requirement:
    // Display all products with the number of reviews they have received.
    private static void Example06()
    {
        Console.WriteLine("========== Example 06 ==========");

        var result = FakeRepository.Products
            .GroupJoin(
                FakeRepository.Reviews,
                product => product.Id,
                review => review.ProductId,
                (product, reviews) => new
                {
                    product.Name,
                    ReviewCount = reviews.Count()
                });

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Name} - {item.ReviewCount} reviews");
        }

        Console.WriteLine();
    }

    // Business Requirement:
    // Display all customers with their orders.
    private static void Example07()
    {
        Console.WriteLine("========== Example 07 ==========");

        var result = FakeRepository.Customers
            .GroupJoin(
                FakeRepository.Orders,
                customer => customer.Id,
                order => order.CustomerId,
                (customer, orders) => new
                {
                    Customer = $"{customer.FirstName} {customer.LastName}",
                    Orders = orders
                });

        foreach (var item in result)
        {
            Console.WriteLine(item.Customer);

            foreach (var order in item.Orders)
            {
                Console.WriteLine($"   Order #{order.Id}");
            }

            Console.WriteLine();
        }
    }

    // Business Requirement:
    // Display all categories with the number of products in each category.
    private static void Example08()
    {
        Console.WriteLine("========== Example 08 ==========");

        var result = FakeRepository.Categories
            .GroupJoin(
                FakeRepository.Products,
                category => category.Id,
                product => product.CategoryId,
                (category, products) => new
                {
                    category.Name,
                    ProductCount = products.Count()
                });

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Name}: {item.ProductCount}");
        }

        Console.WriteLine();
    }

    // Business Requirement:
    // Display premium customers and the total amount of their orders.
    private static void Example09()
    {
        Console.WriteLine("========== Example 09 ==========");

        var result = FakeRepository.Customers
            .Where(c => c.IsPremium)
            .GroupJoin(
                FakeRepository.Orders,
                customer => customer.Id,
                order => order.CustomerId,
                (customer, orders) => new
                {
                    Customer = $"{customer.FirstName} {customer.LastName}",
                    TotalSpent = orders.Sum(o => o.TotalAmount)
                });

        foreach (var item in result)
        {
            Console.WriteLine($"{item.Customer} - {item.TotalSpent:C}");
        }

        Console.WriteLine();
    }

    // Business Requirement:
    // Display every category with all available products sorted by price.
    private static void Example10()
    {
        Console.WriteLine("========== Example 10 ==========");

        var result = FakeRepository.Categories
            .GroupJoin(
                FakeRepository.Products.Where(p => p.Stock > 0),
                category => category.Id,
                product => product.CategoryId,
                (category, products) => new
                {
                    category.Name,
                    Products = products.OrderBy(p => p.Price)
                });

        foreach (var category in result)
        {
            Console.WriteLine(category.Name);

            foreach (var product in category.Products)
            {
                Console.WriteLine($"   {product.Name} - {product.Price:C}");
            }

            Console.WriteLine();
        }
    }
}