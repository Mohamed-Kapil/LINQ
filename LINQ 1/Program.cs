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

        }
    }
}

  
