using ContosoPizza.Data;
using System;
using System.Collections.Generic;
using System.Text;

using ContosoPizza.Models;

namespace ContosoPizza.Operations;

public class Update
{
    public void Product(string name, decimal newPrice)
    {
        using var context = new ContosoPizzaContext();

        //Update a product's price using Fluent API syntax
        var products = context.Products
            .Where(p => p.Name == name)
            .FirstOrDefault(); // first oder default object of query result

        if (products != null)
        {
            products.Price = newPrice;
            context.SaveChanges();
        }

        //Update a product's price using LINQ query syntax
        var products2 = (from p in context.Products
                       where p.Name == name
                       select p).FirstOrDefault();


        if (products2 != null)
        {
            products2.Price = newPrice;
            context.SaveChanges();
        }

     

    }
}
