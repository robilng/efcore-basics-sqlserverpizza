using ContosoPizza.Data;
using ContosoPizza.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ContosoPizza.Operations
{
    public class Read
    {
        public void Product(decimal minPrice)
        {
            using var context = new ContosoPizzaContext();

            // Read products from the database using Fluent API syntax
            var products = context.Products
                .Where(p => p.Price > minPrice)
                .OrderBy(p => p.Name);
            

            // Read products from the database using LINQ query syntax
            var products2 = from p in context.Products
                            where p.Price > minPrice //m = decimal literal
                            orderby p.Name
                            select p;

            foreach (var p in products)
            {
                Console.WriteLine($"Id: {p.Id}");
                Console.WriteLine($"Name: {p.Name}");
                Console.WriteLine($"Price: {p.Price}");
                Console.WriteLine(new string('-', 20));
            }

        }
    }
}
