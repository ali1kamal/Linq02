using LINQ.DataSources;
using linq02.Model;
using static LINQ.DataSources.Source;
namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //var result = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);

            //foreach (var item in result)
            //    Console.WriteLine($"{item}");
            #endregion

            #region Q2
            //var result = ProductList.Skip(5).Take(5);

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region Q3
            //var result = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region Q4
            //bool result = ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);

            //Console.WriteLine(result);
            #endregion

            #region Q5
            //int[] ids = { 3, 9, 13, 18 };

            //bool result = ids.Contains(9);

            //Console.WriteLine(result);
            #endregion

            #region Q6
            //var result = ProductList.GroupBy(p => p.Category);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);
            //    Console.WriteLine(item.Count());
            //}
            #endregion

            #region Q7
            //var result = ProductList.GroupBy(p => p.ProductName).Select(g => new
            //                                                    {
            //                                                        Category = g.Key,
            //                                                        ProductNames = g.Select(p => p.ProductName)
            //                                                    });

            //foreach (var group in result)
            //{
            //    Console.WriteLine(group.Category);

            //    foreach (var name in group.ProductNames)
            //        Console.WriteLine(name);
            //}
            #endregion

            #region Q8
            //var result = ProductList.GroupBy(p => p.ProductName).Where(g => g.Count() > 3).Select(g => g.Key);

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region Q9
            //var result =
            //        from c in CustomerList
            //        group c by c.Country into g
            //        select new
            //        {
            //            Country = g.Key,
            //            Count = g.Count(),
            //            TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
            //        };

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Country: {item.Country}");
            //    Console.WriteLine($"Customer Count: {item.Count}");
            //    Console.WriteLine($"Total Order Value: {item.TotalOrderValue}");
            //}
            #endregion

            #region Q10
            //var cheapest = ProductList.Min(p => p.UnitPrice);

            //var expensive = ProductList.Max(p => p.UnitPrice);

            //Console.WriteLine($"Cheapest: {cheapest}");
            //Console.WriteLine($"Most Expensive: {expensive}");
            #endregion

            #region Q11
            //انا بدلت العاشر مع الحداشر يا هندسه معلش
            //var result = ProductList.Sum(p => p.UnitsInStock);

            //Console.WriteLine(result);
            #endregion

            #region Q12
            //var result = ProductList.Select(p => p.Category).Distinct();

            //foreach (var item in result)
            //    Console.WriteLine(item);


            #endregion

            #region Q13
            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };

            //var result = setA.Except(setB);

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region Q14
            //string[] list1 = { "Germany", "France", "UK", "Spain" };

            //string[] list2 = { "france", "SPAIN", "Italy" };

            //var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

            //foreach (var country in result)
            //    Console.WriteLine(country);
            #endregion

            #region Q15
            //Dictionary<int, Product> productsDictionary = ProductList.ToDictionary(p => p.ProductID);

            //var result = productsDictionary[18];

            //Console.WriteLine(result);
            #endregion

            #region Q16
            //var result = ProductList.First(p => p.UnitPrice > 50);

            //Console.WriteLine(result);
            #endregion

            #region Q17
            //var result = ProductList.FirstOrDefault(p => p.UnitPrice > 500);

            //Console.WriteLine(result);
            #endregion

            #region Q18
            //var result = Enumerable.Range(1, 10).Select(n => 7 * n);

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region Q19
            //var result = Enumerable.Range(1, 30).Where(n => n % 2 == 0);

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region Q20
            //var result = ProductList.Take(3).Select(p => p.ProductName)
            //    .Concat(CustomerList.Take(3).Select(c => c.CustomerName));

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region Q21
            var result = Source.ProductList.Zip(CustomerList,(p, c) => $"{p.ProductName} sold to {c.CustomerName}");

            foreach (var item in result)
                Console.WriteLine(item);
            #endregion
        }
    }
}
