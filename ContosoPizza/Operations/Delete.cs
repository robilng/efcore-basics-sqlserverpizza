using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

using ContosoPizza.Data;

namespace ContosoPizza.Operations
{
    public class Delete
    {
        public void Product(string name)
        {
            using var context = new ContosoPizzaContext();

            // Delete a product using Fluent API syntax
            var product = context.Products
                .Where(p => p.Name == name)
                .FirstOrDefault(); // first oder default object of query result

            if (product != null)
            {
                context.Remove(product);
                context.SaveChanges();
            }


            // Delete a product using LINQ query syntax
            var product2 = (from p in context.Products
                            where p.Name == "Veggie Special"
                            select p).FirstOrDefault();

            if (product2 != null)
            { 
                context.Remove(product2);
                context.SaveChanges();
            }

        }
    }
}
