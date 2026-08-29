using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using static System.Net.WebRequestMethods;

namespace Assignment_2_ADV.Products
{
    internal class Product
    {
        #region Properites
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Category { get; set; } 
        public double Price { get; set; }
        public int Stock { get; set; } 
        #endregion

        #region Bool_Method
        public static bool IsElectronics(Product product) => product.Category == "Electronics";
        public static bool IsUnder50(Product product) => product.Price < 50;
        public static bool IsInStock(Product product) => product.Stock > 0;
        public static bool IsClothingsUnder100(Product product) => (product.Category == "Clothing" && product.Stock > 0);
        #endregion

        #region Method
        public static void SmallReport(Product p) => Console.WriteLine($"{p.Name} - Price= {p.Price}$  ");
        public static void DetailedReport(Product p) => Console.WriteLine($"[{p.Category}] Name= {p.Name} | Price :{p.Price}$ | Stock : {p.Stock} ");
        public static string SummaryList (Product p) => $"{p.Name} (Price :{p.Price}$)";
        public static string PriceLabel (Product p)
        {
            if (p.Price > 100)
            {
                return $"{p.Name} : Expensive!";
            } 
            else
                return $"{p.Name} : Affordable";
        }

        public static bool LowStock(Product p)
        {
            bool result=false;

            if(p.Stock < 20)
            {
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left");
                result = true;
            }

            return result;
          
        }
        public override string ToString() => $"{Name} - Price= {Price}$ ( Stock : {Stock} ) ";

        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> p1 = new();

            if (products.Count > 0 && products is not null)
            {
                foreach (Product p in products)
                {
                    if (filter.Invoke(p))
                    {
                        p1.Add(p);
                    }
                }
            }
            return p1;
        }

        public static List<Product> PrintReport(List<Product> products, Action<Product> pro)
        {
            List<Product> p1 = new();

            if (products.Count > 0 && products is not null)
            {
                foreach (Product p in products)
                {
                    pro.Invoke(p);
                }
            }
            return p1;
        } 
        public static List<string> TransformProducts(List<Product> products, Func<Product,string> pro)
        {
            List<string> p1 = new();

            if (products.Count > 0 && products is not null)
            {
                foreach (Product p in products)
                {
                    string s = pro.Invoke(p);
                    p1.Add(s);
                }
            }
           return p1;
        } 
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> pro)
        {
            List<Product> p1 = new();

            if (products.Count > 0 && products is not null)
            {
                foreach (Product p in products)
                {
                    if(pro.Invoke(p))
                    {
                        p1.Add(p);
                    }
                }
            }
           return p1;
        } 


        #endregion
    }

}
