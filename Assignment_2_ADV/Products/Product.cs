using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_2_ADV.Products
{
    internal class Product
    {
        public int Id { get; set; }
        public string ?Name { get; set; }
        public string ?Category { get; set; } // "Electronics", "Clothing", "Food", "Books"
        public double Price { get; set; }
        public int Stock { get; set; }

        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> p1= new ();

           if(products.Count > 0 && products is not null)
            {
                foreach(Product p in products)
                {
                    if(filter.Invoke(p))
                    {
                        p1.Add(p);
                    }
                }
            }
           return p1;
        }

        public static bool IsElectronics(Product product) => product.Category == "Electronics";
        public static bool IsUnder50(Product product) => product.Price < 50;
        public static bool IsInStock(Product product) => product.Stock > 0;
        public static bool IsClothingsUnder100(Product product) => (product.Category == "Clothing" && product.Stock > 0);

        public override string ToString()
        {
           return $"{Name} - Price= {Price}$ ( Stock : {Stock} ) ";
        }
    }
}
