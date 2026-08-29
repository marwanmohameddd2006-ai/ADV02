
using Assignment_2_ADV.Products;
using System.Security.Cryptography.X509Certificates;
namespace Assignment_2_ADV
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Products List 
            List<Product> catalog = new()
             {
               new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
               new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
               new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
               new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
               new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
               new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
               new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
               new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
               new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
               new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
             };
            #endregion

            #region Task01-Smart Product Search

            //List<Product> IsElectronics = Product.SearchProducts(catalog , Product.IsElectronics);
            //Console.WriteLine("...Electronics-");
            //foreach (Product product in IsElectronics)
            //    Console.WriteLine(product);

            //Console.WriteLine("\n");

            //List<Product> IsUnder50 = Product.SearchProducts(catalog, Product.IsUnder50);
            //Console.WriteLine("...Under_50$-");
            //foreach (Product product in IsUnder50)
            //    Console.WriteLine(product);

            //Console.WriteLine("\n");

            //List<Product> IsInStock = Product.SearchProducts(catalog, Product.IsInStock);
            //Console.WriteLine("...InStock-");
            //foreach (Product product in IsInStock)
            //    Console.WriteLine(product);
            //Console.WriteLine("\n");

            //List<Product> IsClothingsUnder100 = Product.SearchProducts(catalog, Product.IsClothingsUnder100);
            //Console.WriteLine("...Clothings_Under_100$-");
            //foreach (Product product in IsClothingsUnder100)
            //    Console.WriteLine(product);


            #endregion

            #region Task03-Custom Report Generator 
            #region 03.1
            // List<Product> products = Product.PrintReport(catalog , Product.DetailedReport);
            #endregion

            #region 03.2
            //List<string> products2 = Product.TransformProducts(catalog, Product.SummaryList);
            //Console.WriteLine("...SummaryList-");
            //foreach (string product in products2)
            //    Console.WriteLine(product);

            //Console.WriteLine("\n");

            //List<string> products3 = Product.TransformProducts(catalog, Product.PriceLabel);
            //Console.WriteLine("...PriceLabel-");
            //foreach (string product in products3)
            //    Console.WriteLine(product);

            #endregion

            #region 03.3
            //List<Product> products4 = Product.FilterProducts(catalog, Product.LowStock);
            #endregion
            #endregion


        }
    }
}
