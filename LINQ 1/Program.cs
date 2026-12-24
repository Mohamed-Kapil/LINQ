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
            // 3. Sort all products by UnitPrice (ascending).
            // Print each product's name and price.

            var sortedByPrice = ProductList
                .OrderBy(p => p.UnitPrice);

            foreach (var p in sortedByPrice)
            {
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            }
            #endregion
        }
    }
}

  
