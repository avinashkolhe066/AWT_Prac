using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication4.Controllers
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
    }

    public class HomeController : Controller
    {
        // Simulate a database with a static list
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 70000 },
            new Product { Id = 2, Name = "Phone", Price = 20000 },
            new Product { Id = 3, Name = "HeadPhones", Price = 5000 },
            new Product { Id = 4, Name = "Speaker", Price = 10000 },
            new Product { Id = 5, Name = "Computer", Price = 80000 }
        };

        public ActionResult Index(string name = "", string price = "", string actionType = "")
        {
            ViewBag.Name = name;
            ViewBag.Price = price;
            List<Product> displayProducts = products;

            if (actionType == "insert")
            {
                int parsedPrice;
                if (!string.IsNullOrWhiteSpace(name) && int.TryParse(price, out parsedPrice))
                {
                    int newId = products.Count > 0 ? products.Max(p => p.Id) + 1 : 1;
                    products.Add(new Product { Id = newId, Name = name, Price = parsedPrice });
                }
            }
            else if (actionType == "search")
            {
                displayProducts = products.Where(p => p.Name.ToLower().Contains(name.ToLower())).ToList();
            }

            ViewBag.Products = displayProducts;
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}