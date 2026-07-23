using LinqMasterProject.Data;
using LinqMasterProject.Models;

namespace LinqMasterProject.Scenarios;

public static class FilteringExamples
{
    public static void Run()
    {
        //Example01();
       // Example02();
        //Example03();
        //Example04();
    //     Example05();
       // Example06();
    //     Example07();
    //     Example08();
    //     Example09();
    //     Example10();
     }

    // Query:
    // Get all products whose price is greater than or equal to $1000.
    private static void Example01()
    {
        Console.WriteLine("========== Example 01 ==========");

        var products=FakeRepository.Products.Where(p=>p.Price>=1000);


        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C}");
        } 

    }

    // Query:
    // Get all products that are currently out of stock.
    private static void Example02()
    {
        Console.WriteLine("========== Example 02 ==========");

        var productsoutOfStock = FakeRepository.Products.Where(p => p.Stock == 0); 
        
        foreach (var product in productsoutOfStock)
        {
            Console.WriteLine($"{product.Name} - Stock: {product.Stock}");
        } 


        Console.WriteLine();
    }

    // Query:
    // Get all premium customers.
    private static void Example03()
    {
        Console.WriteLine("========== Example 03 ==========");

       var premiumCustomers = FakeRepository.Customers.Where(c => c.IsPremium);

        foreach (var customer in premiumCustomers)
        {
            Console.WriteLine($"{customer.FirstName} {customer.LastName} - Premium: {customer.IsPremium} ");
        }

        Console.WriteLine(); 

    }

    // Query:
    // Get all customers from Egypt.
    private static void Example04()
    {
        Console.WriteLine("========== Example 04 ==========");

       var customersFromEgypt =FakeRepository.Customers.Where(c=>c.Country=="Egypt"); 

       foreach (var customer in customersFromEgypt)
        {
            Console.WriteLine($"{customer.FirstName} {customer.LastName} - Country: {customer.Country}");
        } 
        Console.WriteLine();
    }

    // Query:
    // Get all delivered orders.
    private static void Example05()
    {
        Console.WriteLine("========== Example 05 ==========");

        var orders = FakeRepository.Orders
            .Where(o => o.Status == "Delivered");

        foreach (var order in orders)
        {
            Console.WriteLine($"{order.Id} - {order.Status}");
        }

        Console.WriteLine();
    }

    // Query:
    // Get all reviews with a rating of 5.
    private static void Example06()
    {
        Console.WriteLine("========== Example 06 ==========");

       var reviews = FakeRepository.Reviews.Where(r => r.Rating == 5); 

       foreach (var review in reviews)
        {
            Console.WriteLine($"{review.Rating} - {review.Comment}");
        } 
        Console.WriteLine();
    }

    // Query:
    // Get all products whose price is greater than $1000 and are available in stock.
    private static void Example07()
    {
        Console.WriteLine("========== Example 07 ==========");

        var products = FakeRepository.Products
            .Where(p => p.Price >= 1000 && p.Stock > 0);

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name} - {product.Price:C} - Stock: {product.Stock}");
        }

        Console.WriteLine();
    }

    // Query:
    // Get all customers who are premium and older than 30 years.
    private static void Example08()
    {
        Console.WriteLine("========== Example 08 ==========");

        var customers = FakeRepository.Customers
            .Where(c => c.IsPremium && c.Age > 30);

        foreach (var customer in customers)
        {
            Console.WriteLine($"{customer.FirstName} {customer.LastName} ({customer.Age})");
        }

        Console.WriteLine();
    }

    // Query:
    // Get all orders that were delivered and have a total amount greater than $1000.
    private static void Example09()
    {
        Console.WriteLine("========== Example 09 ==========");

        var orders = FakeRepository.Orders
            .Where(o => o.Status == "Delivered" &&
                        o.TotalAmount > 1000);

        foreach (var order in orders)
        {
            Console.WriteLine($"{order.Id} - {order.TotalAmount:C}");
        }

        Console.WriteLine();
    }

    // Query:
    // Get all reviews that have a rating less than 3 and contain the word "bad" in the comment.
    private static void Example10()
    {
        Console.WriteLine("========== Example 10 ==========");

        var reviews = FakeRepository.Reviews
            .Where(r => r.Rating < 3 &&
                        r.Comment.Contains("bad", StringComparison.OrdinalIgnoreCase));

        foreach (var review in reviews)
        {
            Console.WriteLine($"{review.Rating} - {review.Comment}");
        }

        Console.WriteLine();
    }
}