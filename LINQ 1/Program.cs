 using static LINQ.DataSources.Source;
 namespace LINQ_1
    {
        internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 - Seafood Products

            var seafoodProducts = ProductList
                .Where(p => p.Category == "Seafood");

            foreach (var p in seafoodProducts)
            {
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            }
            #endregion

            #region Q2 - Product Names Only

            var productNames = ProductList
                .Select(p => p.ProductName)
                .ToList();

            foreach (var name in productNames)
            {
                Console.WriteLine(name);
            }
            #endregion

            #region Q3 - Sort by UnitPrice Ascending

            var sortedByPrice = ProductList
                .OrderBy(p => p.UnitPrice);

            foreach (var p in sortedByPrice)
            {
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            }
            #endregion

            #region Q4 - UnitPrice Between 10 and 30

            var midRangeProducts = ProductList
                .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            foreach (var p in midRangeProducts)
            {
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            }
            #endregion

            #region Q5 - In-Stock Condiments

            var inStockCondiments = ProductList
                .Where(p => p.UnitsInStock > 0 && p.Category == "Spices & Condiments");

            foreach (var p in inStockCondiments)
            {
                Console.WriteLine($"{p.ProductName} - Stock: {p.UnitsInStock}");
            }
            #endregion

            #region Q6 - Anonymous Type (Name, Price, StockStatus)

            var productSummary = ProductList.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

            foreach (var item in productSummary)
            {
                Console.WriteLine($"{item.Name} | {item.Price} | {item.StockStatus}");
            }
            #endregion

            #region Q7 - Product Name with 1-Based Position

            var numberedProducts = ProductList
                .Select((p, index) => $"{index + 1}. {p.ProductName}");

            foreach (var item in numberedProducts)
            {
                Console.WriteLine(item);
            }
            #endregion

            #region Q8 - Sort by Category Asc then UnitPrice Desc

            var sortedProducts = ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);

            foreach (var p in sortedProducts)
            {
                Console.WriteLine($"{p.Category} | {p.ProductName} | {p.UnitPrice}");
            }
            #endregion

            #region Q9 - Beverages Sorted by UnitsInStock Desc

            var beverages = ProductList
                .Where(p => p.Category == "Beverages")
                .OrderByDescending(p => p.UnitsInStock);

            foreach (var p in beverages)
            {
                Console.WriteLine($"{p.ProductName} - Stock: {p.UnitsInStock}");
            }
            #endregion

            #region Q10 - Orders in 1997 or Later (Query Syntax)


            var recentOrders = from c in CustomerList
                               from o in c.Orders
                               where o.OrderDate.Year >= 1997
                               select new
                               {
                                   c.CustomerID,
                                   o.OrderDate
                               };

            foreach (var order in recentOrders)
            {
                Console.WriteLine($"{order.CustomerID} - {order.OrderDate:yyyy-MM-dd}");
            }
            #endregion

            #region Q11 - Position Number Alongside ProductName

            var productsWithPosition = ProductList
                .Select((p, index) => new
                {
                    Position = index + 1,
                    Name = p.ProductName
                });

            foreach (var item in productsWithPosition)
            {
                Console.WriteLine($"{item.Position}: {item.Name}");
            }
            #endregion

            #region Q12 - Sort Words by Length then Case-Insensitive


            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sortedWords = Arr
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            foreach (var word in sortedWords)
            {
                Console.WriteLine(word);
            }
            #endregion

            #region Q13 - Reversed Digits with Second Letter 'i'

            string[] digitsArr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var reversedDigits = digitsArr
                .Where(d => d.Length > 1 && d[1] == 'i')
                .Reverse()
                .ToList();

            foreach (var d in reversedDigits)
            {
                Console.WriteLine(d);
            }
            #endregion
        }
    }
}

  
