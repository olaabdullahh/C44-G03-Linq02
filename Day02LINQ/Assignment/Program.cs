namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task01
            //var result = ProductList?.FirstOrDefault(p => p.UnitsInStock == 0);
            //Console.WriteLine(result);
            #endregion
            #region Task02
            //var result = ProductList?.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(result);
            #endregion
            #region Task03
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Where((n) => n > 5).Skip(1).FirstOrDefault();
            #endregion
            #region Task04
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Count((n) => n % 2 != 0);
            #endregion
            #region Task05
            //var result = CustomerList.Select((c) => new
            //{
            //    c.CustomerID,
            //    OrderCount = c.Orders.Count()
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Task06
            //var result = ProductList?.GroupBy((p) => p.Category)
            //.Select((g) => new
            //{
            //    Category = g.Key,
            //    ProductCount = g.Count()
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Category);
            //    foreach (var item1 in result)
            //    {
            //        Console.WriteLine($"\t{item1.ProductCount}");
            //    }
            //}
            #endregion
            #region Task07
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Sum();
            //Console.WriteLine(result);
            #endregion
            #region Task08
            // I honstly got some help by chatGPT to figure this one out
            //var result = File.ReadLines("dictionary_english.txt")
            //              .Sum((word) => word.Length);

            //Console.WriteLine(result);
            #endregion
            #region Task09
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //int shortestLength = words.Min((w) => w.Length);
            //Console.WriteLine($"Shortest word length : {shortestLength}");
            #endregion
            #region Task10
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //int longestLength = words.Max((w) => w.Length);

            //Console.WriteLine($"Longest word length: {longestLength}");
            #endregion
            #region Task11
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result = words.Average((w) => w.Length);

            //Console.WriteLine($"Average word length: {result}");
            #endregion
            #region Task12
            //var result = ProductList?.GroupBy((p) => p.Category)
            //.Select((g) => new
            //{
            //    Category = g.Key,
            //    TotalUnits = g.Sum((p) => p.UnitsInStock)
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category} :: {item.TotalUnits}");
            //}
            #endregion
            #region Task13
            //var result = ProductList?.GroupBy((p)=>p.Category)
            //    .Select((g) => new
            //    {
            //        Category = g.Key,
            //        CheapestPrice = g.Min((p) => p.UnitPrice)
            //    });
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category} :: {item.CheapestPrice:C}");
            //}
            #endregion
            #region Task14
            //var result = from p in ProductList
            //             group p by p.Category into g
            //             let minPrice = g.Min((p) => p.UnitPrice)
            //             from prod in g
            //             where prod.UnitPrice == minPrice
            //             select new
            //             {
            //                 Category = g.Key,
            //                 prod.ProductName,
            //                 Price = prod.UnitPrice
            //             };

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category} :: {item.ProductName} ({item.Price:C})");
            //}
            #endregion
            #region Task15
            //var result = ProductList?.GroupBy(p => p.Category)
            //        .Select((g) => new
            //        {
            //            Category = g.Key,
            //            MostExpensivePrice = g.Max((p) => p.UnitPrice)
            //        });

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category} :: {item.MostExpensivePrice:C}");
            //}
            #endregion
            #region Task16
            //var result = from p in ProductList
            //             group p by p.Category into g
            //             let maxPrice = g.Max(p => p.UnitPrice)
            //             from prod in g
            //             where prod.UnitPrice == maxPrice
            //             select new
            //             {
            //                 Category = g.Key,
            //                 prod.ProductName,
            //                 Price = prod.UnitPrice
            //             };

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category} → {item.ProductName} ({item.Price:C})");
            //}
            #endregion
            #region Task17
            //var result = ProductList.GroupBy((p) => p.Category)
            //                                     .Select((g) => new
            //                                     {
            //                                         Category = g.Key,
            //                                         AveragePrice = g.Average((p) => p.UnitPrice)
            //                                     });

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category} :: {item.AveragePrice:F2}");
            //}
            #endregion
            #region Task18
            //var result = ProductList?.Select(p => p.Category).Distinct();

            //foreach (var category in result)
            //{
            //    Console.WriteLine(category);
            //}
            #endregion
            #region Task19
            //var result = ProductList.Select((p) => p.ProductName?.FirstOrDefault())
            //                        .Union(CustomerList.Select(c => c.CustomerName?.FirstOrDefault()))
            //                        .Where(ch => ch.HasValue)
            //                        .Select(ch => ch.Value);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Task20
            //var result = ProductList.Select((p) => p.ProductName?.FirstOrDefault())
            //                        .Where((ch) => ch.HasValue)
            //                        .Select((ch) => ch.Value)
            //                        .Intersect(CustomerList.Select((c) => c.CustomerName?.FirstOrDefault())
            //                                               .Where((ch) => ch.HasValue)
            //                                               .Select((ch) => ch.Value));

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Task21
            //var result = ProductList.Select((p) => p.ProductName?.FirstOrDefault())
            //                        .Where((ch) => ch.HasValue)
            //                        .Select((ch) => ch.Value)
            //                        .Except(CustomerList.Select((c) => c.CustomerName?.FirstOrDefault())
            //                                               .Where((ch) => ch.HasValue)
            //                                               .Select((ch) => ch.Value));

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Task22
            //var result = ProductList?.Select((p) => p.ProductName?.Substring(p.ProductName.Length - 3))
            //                         .Concat(
            //                             CustomerList.Select((c) => c.CustomerName.Substring(c.CustomerName.Length - 3))
            //                         );

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Task23
            //var result = CustomerList?.Where((c) => c.Region == "WA")
            //                          .SelectMany(c => c.Orders)
            //                          .Take(3);

            //foreach (var order in result)
            //{
            //    Console.WriteLine(order.OrderID);
            //}
            #endregion
            #region Task24
            //var result = CustomerList?.Where((c) => c.Region == "WA")
            //                         .SelectMany((c) => c.Orders)
            //                         .Skip(2);

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"OrderID: {item.OrderID}, Date: {item.OrderDate}, Total: {item.Total}");
            //}
            #endregion
            #region Task25
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.TakeWhile((n, index) => n >= index);

            //foreach (var n in result)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region Task26
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.SkipWhile(n => n % 3 != 0);

            //foreach (var n in result)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region Task27
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.SkipWhile((n, index) => n >= index);

            //foreach (var n in result)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region Task28
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //bool containsEi = words.Any(w => w.Contains("ei"));

            //Console.WriteLine(containsEi);
            #endregion
            #region Task29
            //var result = ProductList?.Where((p) => p.UnitsInStock == 0)
            //                        .GroupBy((p) => p.Category);

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Category: {group.Key}");
            //    foreach (var product in group)
            //    {
            //        Console.WriteLine($"   {product.ProductName} (Stock: {product.UnitsInStock})");
            //    }
            //}
            #endregion
            #region Task30
            //var result = ProductList?.GroupBy((p) => p.Category)                          
            //                         .Where((g) => g.All((p) => p.UnitsInStock > 0));       

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Category: {group.Key}");
            //    foreach (var product in group)
            //    {
            //        Console.WriteLine($"   {product.ProductName} (Stock: {product.UnitsInStock})");
            //    }
            //}
            #endregion
            #region Task31
            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            //var result = numbers.GroupBy((n) => n % 5);

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Remainder {group.Key}:");
            //    foreach (var num in group)
            //    {
            //        Console.WriteLine($"\t{num}");
            //    }
            //}
            #endregion
            #region Task32
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result = words.GroupBy((w) => w[0]).OrderBy((g) => g.Key);

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Words starting with '{group.Key}':");
            //    foreach (var word in group)
            //    {
            //        Console.WriteLine($"\t{word}");
            //    }
            //}
            #endregion
            #region Task33
            //string[] Arr = { "from", "salt", "earn", "last", "near", "form" };

            //var result = Arr.GroupBy((w) => w, new AnagramComparer());

            //foreach (var group in result)
            //{
            //    foreach (var word in group)
            //    {
            //        Console.WriteLine(word);
            //    }
            //}
            #endregion




        }
    }
}
