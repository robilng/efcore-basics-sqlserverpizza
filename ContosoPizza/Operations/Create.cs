using System;
using System.Collections.Generic;
using System.Text;

using ContosoPizza.Data;
using ContosoPizza.Models;


namespace ContosoPizza.Operations
{
    public class Create
    {
        public void Product(string name, decimal price)
        {
            // Create an instance of the ContosoPizzaContext class to interact with the database
            using var context = new ContosoPizzaContext(); 

            Product product = new Product
            {
                Name = name,
                Price = price
            };
            context.Products.Add(product);

            try
            {
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                if (ex.InnerException != null)
                {
                    Console.WriteLine(ex.InnerException.Message);
                }
            }

        }
    }
}
