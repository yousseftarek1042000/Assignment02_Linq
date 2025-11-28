namespace Assignment02_Linq
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region LINQ - Element Operators

            //    List<Product> products = new List<Product>()
            //{
            //    new Product { ProductName = "Banana", UnitsInStock = 10, UnitPrice = 1.5 },
            //    new Product { ProductName = "Apple", UnitsInStock = 0, UnitPrice = 2.5 },
            //    new Product { ProductName = "Mango", UnitsInStock = 5, UnitPrice = 4.0 }
            //};

            //    var firstOutOfStock = products.FirstOrDefault(p => p.UnitsInStock == 0);

            //    if (firstOutOfStock != null)
            //        Console.WriteLine($"First product out of stock: {firstOutOfStock.ProductName}");
            //    else
            //        Console.WriteLine("No product is out of stock.");

            //    var expensiveProduct = products.FirstOrDefault(p => p.UnitPrice > 1000);

            //    if (expensiveProduct != null)
            //        Console.WriteLine($"First product with price > 1000: {expensiveProduct.ProductName}");
            //    else
            //        Console.WriteLine("No product has price > 1000.");

            //    int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };


            //    var secondNumberGreaterThan5 = Arr.Where(n => n > 5).Skip(1).FirstOrDefault();

            //    Console.WriteLine($"Second number greater than 5: {secondNumberGreaterThan5}");


            #endregion

            #region LINQ - Aggregate Operators

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };


            //int oddCount = Arr.Count(n => n % 2 != 0);

            //Console.WriteLine($"Number of odd numbers: {oddCount}");

            //////////////////////////////////////////////////////////////////////////////////////////////////


            //List<Order> orders = new List<Order>()
            //{
            //    new Order { OrderId = 1, CustomerId = "C001" },
            //    new Order { OrderId = 2, CustomerId = "C002" },
            //    new Order { OrderId = 3, CustomerId = "C001" },
            //    new Order { OrderId = 4, CustomerId = "C003" },
            //    new Order { OrderId = 5, CustomerId = "C002" }
            //};

            //var customerOrderCount = orders
            //                         .GroupBy(o => o.CustomerId)
            //                         .Select(g => new { CustomerId = g.Key, OrderCount = g.Count() });

            //Console.WriteLine("Customers and their order counts:");
            //foreach (var item in customerOrderCount)
            //{
            //    Console.WriteLine($"Customer: {item.CustomerId}, Orders: {item.OrderCount}");
            //}

            ///////////////////////////////////////////////////////////////////////////////////////////////////////


            //List<Product> products = new List<Product>()
            //{
            //    new Product { ProductName = "Banana", Category = "Fruit" },
            //    new Product { ProductName = "Apple", Category = "Fruit" },
            //    new Product { ProductName = "Mango", Category = "Fruit" },
            //    new Product { ProductName = "Carrot", Category = "Vegetable" },
            //    new Product { ProductName = "Potato", Category = "Vegetable" }
            //};

            //var categoryCount = products
            //                    .GroupBy(p => p.Category)
            //                    .Select(g => new { Category = g.Key, ProductCount = g.Count() });

            //Console.WriteLine("\nCategories and product counts:");
            //foreach (var item in categoryCount)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Products: {item.ProductCount}");
            //}
            /////////////////////////////////////////////////////////////////////////////////////////////////////////

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //int total = Arr.Sum();

            //Console.WriteLine($"\nTotal of numbers in array: {total}");
            //////////////////////////////////////////////////////////////////////////////////////////////////////////


            //string[] words = File.ReadAllLines("dictionary_english.txt");


            //int totalChars = words.Sum(word => word.Length);

            //Console.WriteLine($"Total number of characters in dictionary: {totalChars}");

            //////////////////////////////////////////////////////////////////////////////////////////////////////////


            //string[] words = File.ReadAllLines("dictionary_english.txt");


            //int minLength = words
            //                .Where(w => !string.IsNullOrEmpty(w))
            //                .Min(w => w.Length);

            //Console.WriteLine($"Length of the shortest word: {minLength}");

            ///////////////////////////////////////////////////////////////////////////////////////////////////////////


            //string[] words = File.ReadAllLines("dictionary_english.txt");


            //int maxLength = words
            //                .Where(w => !string.IsNullOrEmpty(w))
            //                .Max(w => w.Length);

            //Console.WriteLine($"Length of the longest word: {maxLength}");


            ///////////////////////////////////////////////////////////////////////////////////////////////////////////


            //string[] words = File.ReadAllLines("dictionary_english.txt");


            //double averageLength = words
            //                        .Where(w => !string.IsNullOrEmpty(w))
            //                        .Average(w => w.Length);

            //Console.WriteLine($"Average length of words: {averageLength:F2}");


            /////////////////////////////////////////////////////////////////////////////////////////////////////////


            //List<Product> products = new List<Product>()
            //{
            //    new Product { ProductName = "Banana", Category = "Fruit", UnitsInStock = 10 },
            //    new Product { ProductName = "Apple", Category = "Fruit", UnitsInStock = 0 },
            //    new Product { ProductName = "Mango", Category = "Fruit", UnitsInStock = 5 },
            //    new Product { ProductName = "Carrot", Category = "Vegetable", UnitsInStock = 7 },
            //    new Product { ProductName = "Potato", Category = "Vegetable", UnitsInStock = 15 }
            //};


            //var totalUnitsByCategory = products
            //                           .GroupBy(p => p.Category)
            //                           .Select(g => new
            //                           {
            //                               Category = g.Key,
            //                               TotalUnitsInStock = g.Sum(p => p.UnitsInStock)
            //                           });

            //Console.WriteLine("Total units in stock per category:");
            //foreach (var item in totalUnitsByCategory)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Total Units: {item.TotalUnitsInStock}");
            //}

            ///////////////////////////////////////////////////////////////////////////////////////////////////////////


            //List<Product> products = new List<Product>()
            //{
            //    new Product { ProductName = "Banana", Category = "Fruit", UnitPrice = 1.5 },
            //    new Product { ProductName = "Apple", Category = "Fruit", UnitPrice = 2.5 },
            //    new Product { ProductName = "Mango", Category = "Fruit", UnitPrice = 4.0 },
            //    new Product { ProductName = "Carrot", Category = "Vegetable", UnitPrice = 0.8 },
            //    new Product { ProductName = "Potato", Category = "Vegetable", UnitPrice = 1.2 }
            //};


            //var cheapestByCategory = products
            //                         .GroupBy(p => p.Category)
            //                         .Select(g => new
            //                         {
            //                             Category = g.Key,
            //                             CheapestPrice = g.Min(p => p.UnitPrice)
            //                         });

            //Console.WriteLine("Cheapest price per category:");
            //foreach (var item in cheapestByCategory)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Cheapest Price: {item.CheapestPrice}");
            //}

            //////////////////////////////////////////////////////////////////////////////////////////////////////////


            //    List<Product> products = new List<Product>()
            //{
            //    new Product { ProductName = "Banana", Category = "Fruit", UnitPrice = 1.5 },
            //    new Product { ProductName = "Apple", Category = "Fruit", UnitPrice = 2.5 },
            //    new Product { ProductName = "Mango", Category = "Fruit", UnitPrice = 1.5 },
            //    new Product { ProductName = "Carrot", Category = "Vegetable", UnitPrice = 0.8 },
            //    new Product { ProductName = "Potato", Category = "Vegetable", UnitPrice = 1.2 }
            //};


            //    var cheapestProductsByCategory = from p in products
            //                                     group p by p.Category into g
            //                                     let minPrice = g.Min(x => x.UnitPrice)
            //                                     from prod in g
            //                                     where prod.UnitPrice == minPrice
            //                                     select new
            //                                     {
            //                                         Category = g.Key,
            //                                         ProductName = prod.ProductName,
            //                                         Price = prod.UnitPrice
            //                                     };

            //    Console.WriteLine("Cheapest products per category:");
            //    foreach (var item in cheapestProductsByCategory)
            //    {
            //        Console.WriteLine($"Category: {item.Category}, Product: {item.ProductName}, Price: {item.Price}");
            //    }

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////


            //    List<Product> products = new List<Product>()
            //{
            //    new Product { ProductName = "Banana", Category = "Fruit", UnitPrice = 1.5 },
            //    new Product { ProductName = "Apple", Category = "Fruit", UnitPrice = 2.5 },
            //    new Product { ProductName = "Mango", Category = "Fruit", UnitPrice = 4.0 },
            //    new Product { ProductName = "Carrot", Category = "Vegetable", UnitPrice = 0.8 },
            //    new Product { ProductName = "Potato", Category = "Vegetable", UnitPrice = 1.2 }
            //};


            //    var mostExpensiveByCategory = products
            //                                  .GroupBy(p => p.Category)
            //                                  .Select(g => new
            //                                  {
            //                                      Category = g.Key,
            //                                      MaxPrice = g.Max(p => p.UnitPrice)
            //                                  });

            //    Console.WriteLine("Most expensive price per category:");
            //    foreach (var item in mostExpensiveByCategory)
            //    {
            //        Console.WriteLine($"Category: {item.Category}, Most Expensive Price: {item.MaxPrice}");
            //    }

            /////////////////////////////////////////////////////////////////////////////////////////////////////////////


            //List<Product> products = new List<Product>()
            //{
            //    new Product { ProductName = "Banana", Category = "Fruit", UnitPrice = 1.5 },
            //    new Product { ProductName = "Apple", Category = "Fruit", UnitPrice = 2.5 },
            //    new Product { ProductName = "Mango", Category = "Fruit", UnitPrice = 4.0 },
            //    new Product { ProductName = "Carrot", Category = "Vegetable", UnitPrice = 0.8 },
            //    new Product { ProductName = "Potato", Category = "Vegetable", UnitPrice = 1.2 },
            //    new Product { ProductName = "Tomato", Category = "Vegetable", UnitPrice = 1.2 }
            //};


            //var mostExpensiveProductsByCategory = from p in products
            //                                      group p by p.Category into g
            //                                      let maxPrice = g.Max(x => x.UnitPrice)
            //                                      from prod in g
            //                                      where prod.UnitPrice == maxPrice
            //                                      select new
            //                                      {
            //                                          Category = g.Key,
            //                                          ProductName = prod.ProductName,
            //                                          Price = prod.UnitPrice
            //                                      };

            //Console.WriteLine("Most expensive products per category:");
            //foreach (var item in mostExpensiveProductsByCategory)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Product: {item.ProductName}, Price: {item.Price}");
            //}

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


            //List<Product> products = new List<Product>()
            //{
            //    new Product { ProductName = "Banana", Category = "Fruit", UnitPrice = 1.5 },
            //    new Product { ProductName = "Apple", Category = "Fruit", UnitPrice = 2.5 },
            //    new Product { ProductName = "Mango", Category = "Fruit", UnitPrice = 4.0 },
            //    new Product { ProductName = "Carrot", Category = "Vegetable", UnitPrice = 0.8 },
            //    new Product { ProductName = "Potato", Category = "Vegetable", UnitPrice = 1.2 }
            //};


            //var averagePriceByCategory = products
            //                             .GroupBy(p => p.Category)
            //                             .Select(g => new
            //                             {
            //                                 Category = g.Key,
            //                                 AveragePrice = g.Average(p => p.UnitPrice)
            //                             });

            //Console.WriteLine("Average price per category:");
            //foreach (var item in averagePriceByCategory)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Average Price: {item.AveragePrice:F2}");
            //}
            /////////////////////////////////////////////////////////////////////////////////////////////////////////////





            #endregion


            #region LINQ - Set Operators

            //List<Product> products = new List<Product>()
            //{
            //    new Product { ProductName = "Banana", Category = "Fruit" },
            //    new Product { ProductName = "Apple", Category = "Fruit" },
            //    new Product { ProductName = "Mango", Category = "Fruit" },
            //    new Product { ProductName = "Carrot", Category = "Vegetable" },
            //    new Product { ProductName = "Potato", Category = "Vegetable" },
            //    new Product { ProductName = "Broccoli", Category = "Vegetable" },
            //    new Product { ProductName = "Chicken", Category = "Meat" }
            //};


            //var uniqueCategories = products
            //                       .Select(p => p.Category)
            //                       .Distinct();

            //Console.WriteLine("Unique categories:");
            //foreach (var category in uniqueCategories)
            //{
            //    Console.WriteLine(category);
            //}
            /////////////////////////////////////////////////////////////////////////////////////////////


            //List<Product> products = new List<Product>()
            //{
            //    new Product { ProductName = "Banana" },
            //    new Product { ProductName = "Apple" },
            //    new Product { ProductName = "Mango" }
            //};

            //List<Customer> customers = new List<Customer>()
            //    {
            //        new Customer { CustomerName = "Alice" },
            //        new Customer { CustomerName = "Bob" },
            //        new Customer { CustomerName = "Charlie" }
            //    };


            //var firstLetters = products.Select(p => p.ProductName[0])
            //                           .Union(customers.Select(c => c.CustomerName[0]));

            //Console.WriteLine("Unique first letters from products and customers:");
            //foreach (var letter in firstLetters)
            //{
            //    Console.WriteLine(letter);
            //}
            //var customerFirstLetters = customers.Select(c => c.CustomerName[0]);

            //var commonFirstLetters = firstLetters.Intersect(customerFirstLetters);

            //Console.WriteLine("Common first letters:");
            //foreach (var letter in commonFirstLetters)
            //{
            //    Console.WriteLine(letter);
            //}


            //var productOnlyFirstLetters = firstLetters.Except(customerFirstLetters);

            //Console.WriteLine("\nProduct first letters not in customer first letters:");
            //foreach (var letter in productOnlyFirstLetters)
            //{
            //    Console.WriteLine(letter);
            //}


            //var lastThreeChars = products.Select(p =>
            //            p.ProductName.Length >= 3 ? p.ProductName.Substring(p.ProductName.Length - 3) : p.ProductName)
            //        .Concat(
            //            customers.Select(c =>
            //            c.CustomerName.Length >= 3 ? c.CustomerName.Substring(c.CustomerName.Length - 3) : c.CustomerName)
            //        );

            //Console.WriteLine("\nLast three characters of all products and customers:");
            //foreach (var str in lastThreeChars)
            //{
            //    Console.WriteLine(str);
            //}

            #endregion


            #region LINQ - Partitioning Operators

            //    List<Order> orders = new List<Order>()
            //{
            //    new Order { OrderId = 1, Customer = "Washington" },
            //    new Order { OrderId = 2, Customer = "Washington" },
            //    new Order { OrderId = 3, Customer = "Washington" },
            //    new Order { OrderId = 4, Customer = "Washington" },
            //    new Order { OrderId = 5, Customer = "New York" }
            //};

            //    var firstThreeOrders = orders
            //                           .Where(o => o.Customer == "Washington")
            //                           .Take(3);

            //    Console.WriteLine("First 3 orders from customers in Washington:");
            //    foreach (var o in firstThreeOrders)
            //    {
            //        Console.WriteLine($"OrderID: {o.OrderId}, Customer: {o.Customer}");
            //    }


            //    var skipFirstTwoOrders = orders
            //                        .Where(o => o.Customer == "Washington")
            //                        .Skip(2);

            //    Console.WriteLine("\nAll but the first 2 orders from customers in Washington:");
            //    foreach (var o in skipFirstTwoOrders)
            //    {
            //        Console.WriteLine($"OrderID: {o.OrderId}, Customer: {o.Customer}");
            //    }

            //    int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //    var result = numbers
            //                 .TakeWhile((num, index) => num >= index);

            //    Console.WriteLine("\nElements until a number is less than its position:");
            //    foreach (var num in result)
            //    {
            //        Console.WriteLine(num);
            //    }
            /////////////////////////////////////////////////////////////////////////////////////////////////////////////

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };


            //var result = numbers.SkipWhile(n => n % 3 != 0);

            //Console.WriteLine("Elements starting from the first divisible by 3:");
            //foreach (var num in result)
            //{
            //    Console.WriteLine(num);
            //}
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////


            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };


            //var result = numbers.SkipWhile((num, index) => num >= index);

            //Console.WriteLine("Elements starting from the first element less than its position:");
            //foreach (var num in result)
            //{
            //    Console.WriteLine(num);
            //}


            #endregion

            #region LINQ - Quantifiers

            //List<Product> products = new List<Product>()
            //{
            //    new Product { ProductName = "Banana", Category = "Fruit", UnitsInStock = 10 },
            //    new Product { ProductName = "Apple", Category = "Fruit", UnitsInStock = 0 },
            //    new Product { ProductName = "Mango", Category = "Fruit", UnitsInStock = 5 },
            //    new Product { ProductName = "Carrot", Category = "Vegetable", UnitsInStock = 7 },
            //    new Product { ProductName = "Potato", Category = "Vegetable", UnitsInStock = 15 }
            //};

            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //bool containsEi = words.Any(w => w.Contains("ei", StringComparison.OrdinalIgnoreCase));
            //Console.WriteLine($"Any word contains 'ei'? {containsEi}");


            //var categoriesWithOutOfStock = products
            //                           .GroupBy(p => p.Category)
            //                           .Where(g => g.Any(p => p.UnitsInStock == 0));

            //Console.WriteLine("\nCategories with at least one product out of stock:");
            //foreach (var g in categoriesWithOutOfStock)
            //{
            //    Console.WriteLine($"Category: {g.Key}");
            //    foreach (var p in g)
            //        Console.WriteLine($"  Product: {p.ProductName}, UnitsInStock: {p.UnitsInStock}");
            //}



            //var categoriesAllInStock = products
            //                      .GroupBy(p => p.Category)
            //                      .Where(g => g.All(p => p.UnitsInStock > 0));

            //Console.WriteLine("\nCategories where all products are in stock:");
            //foreach (var g in categoriesAllInStock)
            //{
            //    Console.WriteLine($"Category: {g.Key}");
            //    foreach (var p in g)
            //        Console.WriteLine($"  Product: {p.ProductName}, UnitsInStock: {p.UnitsInStock}");
            //}


            #endregion


            #region LINQ – Grouping Operators

            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };


            //var groupedByRemainder = numbers
            //                         .GroupBy(n => n % 5);

            //Console.WriteLine("Numbers grouped by remainder when divided by 5:");
            //foreach (var group in groupedByRemainder)
            //{
            //    Console.WriteLine($"Remainder {group.Key}: {string.Join(", ", group)}");
            //}


            //string[] Arr = { "from", "salt", "earn", "last", "near", "form" };

            //var groupedByFirstLetter = Arr
            //                           .GroupBy(w => w[0]); 

            //Console.WriteLine("Words grouped by first letter:");
            //foreach (var group in groupedByFirstLetter)
            //{
            //    Console.WriteLine($"First Letter '{group.Key}': {string.Join(", ", group)}");
            //}
            #endregion
        }
    }
}
