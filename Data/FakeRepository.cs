using LinqMasterProject.Models;

namespace LinqMasterProject.Data;

public static class FakeRepository
{
    public static List<Customer> Customers { get; }
    public static List<Category> Categories { get; }
    public static List<Product> Products { get; }
    public static List<Order> Orders { get; }
    public static List<OrderItem> OrderItems { get; }
    public static List<Review> Reviews { get; }

    static FakeRepository()
    {
        var categoryIds = Enumerable.Range(0, 8).Select(_ => Guid.NewGuid()).ToArray();

        var categories = new List<Category>
        {
            new() { Id = categoryIds[0], Name = "Electronics", Description = "Phones, laptops, and accessories" },
            new() { Id = categoryIds[1], Name = "Books", Description = "Fiction and technical books" },
            new() { Id = categoryIds[2], Name = "Gaming", Description = "Consoles and accessories" },
            new() { Id = categoryIds[3], Name = "Sports", Description = "Equipment and active wear" },
            new() { Id = categoryIds[4], Name = "Home", Description = "Furniture and home essentials" },
            new() { Id = categoryIds[5], Name = "Clothing", Description = "Modern apparel and seasonal wear" },
            new() { Id = categoryIds[6], Name = "Food", Description = "Pantry essentials and treats" },
            new() { Id = categoryIds[7], Name = "Beauty", Description = "Skincare and cosmetics" }
        };

        var productIds = Enumerable.Range(0, 40).Select(_ => Guid.NewGuid()).ToArray();

        var productNames = new[]
        {
            "Smartphone X", "Laptop Pro", "Wireless Headset", "Tablet Air", "Smart Watch",
            "Clean Code", "C# in Depth", "Design Patterns", "The Hobbit", "Domain Driven Design",
            "PlayStation 5", "Xbox Series X", "Gaming Mouse", "Mechanical Keyboard", "Headset Stand",
            "Football", "Tennis Racket", "Running Shoes", "Yoga Mat", "Basketball",
            "Dining Table", "Lamp Shade", "Coffee Maker", "Sofa Cover", "Desk Organizer",
            "Winter Jacket", "Jeans", "T-Shirt", "Sneakers", "Leather Bag",
            "Coffee Beans", "Olive Oil", "Chocolate Box", "Tea Set", "Honey Jar",
            "Moisturizer", "Face Serum", "Shampoo", "Lipstick", "Body Lotion"
        };

        var productPrices = new decimal[]
        {
            1299m, 1899m, 299m, 599m, 249m,
            49m, 55m, 42m, 18m, 64m,
            699m, 649m, 89m, 129m, 24m,
            35m, 180m, 120m, 55m, 42m,
            499m, 79m, 129m, 68m, 29m,
            159m, 89m, 24m, 109m, 199m,
            16m, 14m, 21m, 39m, 12m,
            28m, 36m, 17m, 25m, 19m
        };

        var productStocks = new[]
        {
            18, 9, 0, 27, 14,
            120, 70, 33, 5, 22,
            12, 8, 40, 0, 55,
            200, 30, 45, 60, 0,
            10, 18, 22, 0, 41,
            17, 24, 62, 15, 0,
            90, 52, 44, 18, 0,
            30, 21, 73, 0, 67
        };

        var products = new List<Product>();
        for (var i = 0; i < productNames.Length; i++)
        {
            products.Add(new Product
            {
                Id = productIds[i],
                Name = productNames[i],
                Description = $"High-quality {productNames[i].ToLowerInvariant()} for everyday needs",
                Price = productPrices[i],
                Stock = productStocks[i],
                CategoryId = categoryIds[i % categoryIds.Length]
            });
        }

        var customerIds = Enumerable.Range(0, 20).Select(_ => Guid.NewGuid()).ToArray();

        var customers = new List<Customer>();
        var customerData = new[]
        {
            ("Amr", "Ahmed", "amr.ahmed@example.com", 29, "Egypt", true, new DateTime(2023, 2, 14)),
            ("John", "Smith", "john.smith@example.com", 34, "USA", false, new DateTime(2022, 9, 20)),
            ("Sara", "Ali", "sara.ali@example.com", 27, "Egypt", true, new DateTime(2024, 1, 5)),
            ("David", "Brown", "david.brown@example.com", 41, "Canada", false, new DateTime(2022, 6, 18)),
            ("Mina", "Nabil", "mina.nabil@example.com", 31, "Egypt", false, new DateTime(2023, 8, 2)),
            ("Emily", "Johnson", "emily.johnson@example.com", 26, "USA", true, new DateTime(2021, 11, 12)),
            ("Luca", "Moreau", "luca.moreau@example.com", 38, "France", false, new DateTime(2023, 4, 9)),
            ("Aya", "Khaled", "aya.khaled@example.com", 24, "Egypt", true, new DateTime(2024, 5, 22)),
            ("Anna", "Müller", "anna.muller@example.com", 33, "Germany", false, new DateTime(2022, 12, 1)),
            ("Haruto", "Sato", "haruto.sato@example.com", 29, "Japan", true, new DateTime(2021, 7, 30)),
            ("Noah", "Wilson", "noah.wilson@example.com", 36, "Canada", false, new DateTime(2023, 10, 15)),
            ("Nour", "Hassan", "nour.hassan@example.com", 30, "Egypt", false, new DateTime(2022, 3, 19)),
            ("Sophie", "Martin", "sophie.martin@example.com", 44, "France", true, new DateTime(2020, 8, 27)),
            ("Kai", "Chen", "kai.chen@example.com", 32, "Japan", false, new DateTime(2023, 6, 5)),
            ("Mariam", "Youssef", "mariam.youssef@example.com", 28, "Egypt", false, new DateTime(2022, 1, 14)),
            ("Grace", "Taylor", "grace.taylor@example.com", 39, "USA", true, new DateTime(2021, 5, 11)),
            ("Omar", "Farid", "omar.farid@example.com", 35, "Egypt", false, new DateTime(2023, 9, 25)),
            ("Lea", "Schneider", "lea.schneider@example.com", 25, "Germany", false, new DateTime(2022, 7, 8)),
            ("Ben", "Clark", "ben.clark@example.com", 46, "Canada", false, new DateTime(2024, 3, 16)),
            ("Nadia", "Salem", "nadia.salem@example.com", 30, "Egypt", true, new DateTime(2021, 12, 13))
        };

        for (var i = 0; i < customerData.Length; i++)
        {
            var (firstName, lastName, email, age, country, isPremium, createdAt) = customerData[i];
            customers.Add(new Customer
            {
                Id = customerIds[i],
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Age = age,
                Country = country,
                IsPremium = isPremium,
                CreatedAt = createdAt
            });
        }

        var orderIds = Enumerable.Range(0, 30).Select(_ => Guid.NewGuid()).ToArray();

        var orders = new List<Order>();
        var orderData = new[]
        {
            (0, new DateTime(2024, 4, 10), "Delivered", 1899m),
            (1, new DateTime(2024, 3, 22), "Pending", 349m),
            (2, new DateTime(2024, 2, 15), "Processing", 1299m),
            (3, new DateTime(2024, 1, 7), "Shipped", 998m),
            (4, new DateTime(2023, 12, 30), "Delivered", 499m),
            (5, new DateTime(2023, 11, 14), "Cancelled", 129m),
            (6, new DateTime(2023, 10, 9), "Processing", 249m),
            (7, new DateTime(2023, 9, 18), "Delivered", 159m),
            (8, new DateTime(2023, 8, 3), "Pending", 699m),
            (9, new DateTime(2023, 7, 20), "Shipped", 425m),
            (10, new DateTime(2023, 6, 11), "Delivered", 999m),
            (11, new DateTime(2023, 5, 2), "Processing", 219m),
            (12, new DateTime(2023, 4, 16), "Cancelled", 589m),
            (13, new DateTime(2023, 3, 21), "Delivered", 359m),
            (14, new DateTime(2023, 2, 6), "Pending", 119m),
            (15, new DateTime(2023, 1, 11), "Shipped", 775m),
            (16, new DateTime(2022, 12, 24), "Delivered", 399m),
            (17, new DateTime(2022, 11, 8), "Processing", 179m),
            (18, new DateTime(2022, 10, 5), "Cancelled", 489m),
            (19, new DateTime(2022, 9, 17), "Delivered", 649m),
            (0, new DateTime(2022, 8, 30), "Pending", 259m),
            (1, new DateTime(2022, 7, 12), "Shipped", 499m),
            (2, new DateTime(2022, 6, 4), "Delivered", 889m),
            (3, new DateTime(2022, 5, 22), "Processing", 329m),
            (4, new DateTime(2022, 4, 15), "Cancelled", 145m),
            (5, new DateTime(2022, 3, 9), "Delivered", 599m),
            (6, new DateTime(2022, 2, 1), "Pending", 278m),
            (7, new DateTime(2022, 1, 18), "Shipped", 418m),
            (8, new DateTime(2021, 12, 27), "Delivered", 239m),
            (9, new DateTime(2021, 11, 5), "Processing", 769m)
        };

        for (var i = 0; i < orderData.Length; i++)
        {
            var (customerIndex, orderDate, status, totalAmount) = orderData[i];
            orders.Add(new Order
            {
                Id = orderIds[i],
                CustomerId = customerIds[customerIndex],
                OrderDate = orderDate,
                Status = status,
                TotalAmount = totalAmount
            });
        }

        var orderItemIds = Enumerable.Range(0, 81).Select(_ => Guid.NewGuid()).ToArray();

        var orderItems = new List<OrderItem>();
        var orderItemData = new[]
        {
            (0, 0, 1, 1299m),
            (0, 1, 1, 49m),
            (0, 2, 2, 699m),
            (1, 3, 1, 299m),
            (1, 4, 2, 249m),
            (2, 5, 1, 1899m),
            (2, 6, 1, 55m),
            (2, 7, 1, 399m),
            (3, 8, 2, 35m),
            (3, 9, 1, 120m),
            (4, 10, 1, 129m),
            (4, 11, 1, 24m),
            (5, 12, 1, 699m),
            (5, 13, 1, 89m),
            (6, 14, 1, 49m),
            (6, 15, 1, 16m),
            (7, 16, 2, 129m),
            (7, 17, 1, 39m),
            (8, 18, 1, 599m),
            (8, 19, 1, 29m),
            (9, 20, 1, 159m),
            (9, 21, 1, 79m),
            (10, 22, 1, 999m),
            (10, 23, 1, 89m),
            (10, 24, 1, 35m),
            (11, 25, 1, 49m),
            (11, 26, 2, 24m),
            (12, 27, 1, 599m),
            (12, 28, 1, 19m),
            (13, 29, 1, 180m),
            (13, 30, 1, 109m),
            (14, 31, 1, 35m),
            (14, 32, 1, 17m),
            (15, 33, 2, 1299m),
            (15, 34, 1, 55m),
            (16, 35, 1, 499m),
            (16, 36, 1, 24m),
            (17, 37, 1, 1899m),
            (17, 38, 1, 17m),
            (18, 39, 1, 159m),
            (18, 40, 2, 79m),
            (19, 41, 1, 649m),
            (19, 42, 1, 29m),
            (20, 43, 1, 289m),
            (20, 44, 1, 42m),
            (21, 45, 1, 699m),
            (21, 46, 1, 120m),
            (22, 47, 1, 249m),
            (22, 48, 1, 16m),
            (23, 49, 2, 129m),
            (23, 50, 1, 49m),
            (24, 51, 2, 75m),
            (24, 52, 1, 18m),
            (25, 53, 1, 599m),
            (25, 54, 1, 35m),
            (26, 55, 1, 249m),
            (26, 56, 1, 19m),
            (27, 57, 1, 129m),
            (27, 58, 1, 42m),
            (28, 59, 2, 89m),
            (28, 60, 1, 39m),
            (29, 61, 1, 1299m),
            (29, 62, 1, 24m),
            (0, 63, 1, 35m),
            (0, 64, 1, 19m),
            (1, 65, 1, 129m),
            (1, 66, 1, 55m),
            (2, 67, 1, 648m),
            (2, 68, 1, 17m),
            (3, 69, 1, 89m),
            (3, 70, 2, 24m),
            (4, 71, 1, 499m),
            (4, 72, 1, 29m),
            (5, 73, 1, 129m),
            (5, 74, 1, 42m),
            (6, 75, 1, 249m),
            (6, 76, 1, 16m),
            (7, 77, 1, 599m),
            (7, 78, 1, 21m),
            (8, 79, 2, 35m),
            (8, 80, 1, 19m)
        };

        for (var i = 0; i < orderItemData.Length; i++)
        {
            var (orderIndex, productIndex, quantity, unitPrice) = orderItemData[i];
            orderItems.Add(new OrderItem
            {
                Id = orderItemIds[i],
                OrderId = orderIds[orderIndex % orderIds.Length],
                ProductId = productIds[productIndex % productIds.Length],
                Quantity = quantity,
                UnitPrice = unitPrice
            });
        }

        var reviewIds = Enumerable.Range(0, 30).Select(_ => Guid.NewGuid()).ToArray();

        var reviews = new List<Review>();
        var reviewData = new[]
        {
            (0, 0, 5, "Excellent quality and fast delivery.", new DateTime(2024, 4, 5)),
            (1, 1, 4, "Very satisfied with the purchase.", new DateTime(2024, 3, 18)),
            (2, 2, 5, "Great value for the price.", new DateTime(2024, 2, 10)),
            (3, 3, 3, "Works exactly as expected.", new DateTime(2024, 1, 22)),
            (4, 4, 4, "Would recommend this to others.", new DateTime(2023, 12, 15)),
            (5, 5, 5, "Solid build and nice design.", new DateTime(2023, 11, 8)),
            (6, 6, 2, "Helpful support and smooth experience.", new DateTime(2023, 10, 2)),
            (7, 7, 4, "A little expensive, but worth it.", new DateTime(2023, 9, 12)),
            (8, 8, 5, "Reliable and durable.", new DateTime(2023, 8, 25)),
            (9, 9, 4, "Great product overall.", new DateTime(2023, 7, 9)),
            (10, 10, 5, "Fantastic experience from start to finish.", new DateTime(2023, 6, 17)),
            (11, 11, 4, "Comfortable and stylish.", new DateTime(2023, 5, 28)),
            (12, 12, 3, "Good but could be better.", new DateTime(2023, 4, 20)),
            (13, 13, 5, "Excellent craftsmanship.", new DateTime(2023, 3, 14)),
            (14, 14, 4, "Very practical and useful.", new DateTime(2023, 2, 6)),
            (15, 15, 5, "I loved this item.", new DateTime(2023, 1, 29)),
            (16, 16, 3, "Fine product for the price.", new DateTime(2022, 12, 22)),
            (17, 17, 4, "Reliable and easy to use.", new DateTime(2022, 11, 17)),
            (18, 18, 5, "One of my favorite purchases.", new DateTime(2022, 10, 30)),
            (19, 19, 2, "Not what I expected.", new DateTime(2022, 9, 12)),
            (0, 20, 4, "Great quality and modern look.", new DateTime(2022, 8, 5)),
            (1, 21, 5, "Would buy again without hesitation.", new DateTime(2022, 7, 18)),
            (2, 22, 3, "Good value for a casual use.", new DateTime(2022, 6, 15)),
            (3, 23, 4, "Perfect fit for my needs.", new DateTime(2022, 5, 9)),
            (4, 24, 5, "Really impressed with the finish.", new DateTime(2022, 4, 11)),
            (5, 25, 4, "Right balance of quality and price.", new DateTime(2022, 3, 2)),
            (6, 26, 5, "Exceptional performance.", new DateTime(2022, 2, 14)),
            (7, 27, 3, "Useful and affordable.", new DateTime(2022, 1, 7))
        };

        for (var i = 0; i < reviewData.Length; i++)
        {
            var (customerIndex, productIndex, rating, comment, createdAt) = reviewData[i];
            reviews.Add(new Review
            {
                Id = reviewIds[i],
                ProductId = productIds[productIndex % productIds.Length],
                CustomerId = customerIds[customerIndex % customerIds.Length],
                Rating = rating,
                Comment = comment,
                CreatedAt = createdAt
            });
        }

        Categories = categories;
        Products = products;
        Customers = customers;
        Orders = orders;
        OrderItems = orderItems;
        Reviews = reviews;
    }
}
