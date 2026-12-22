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

        public void Customer(int id)
        {
            using var context = new ContosoPizzaContext();
            // Read customers from the database using Fluent API syntax
            var customers = context.Customers
                .Where(c => c.Id == id)
                .OrderBy(c => c.FirstName);
            // Read customers from the database using LINQ query syntax
            var customers2 = from c in context.Customers
                             where c.Id == id   
                             orderby c.FirstName
                             select c;
            foreach (var c in customers)
            {
                Console.WriteLine($"Id: {c.Id}");
                Console.WriteLine($"First Name: {c.FirstName}");
                Console.WriteLine($"Last Name: {c.LastName}");
                Console.WriteLine($"Address: {c.Address}");
                Console.WriteLine($"Phone Number: {c.PhoneNumber}");
                Console.WriteLine($"Email: {c.Email}");
                Console.WriteLine(new string('-', 20));
            }
        }
    }
}
