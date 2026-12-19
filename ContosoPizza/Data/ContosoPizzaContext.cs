using ContosoPizza.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Extensions.Configuration;

namespace ContosoPizza.Data
{
    public class ContosoPizzaContext : DbContext // Class that represents the database context for the ContosoPizza application
    {
        public DbSet<Customer> Customers { get; set; } = null!; // DbSet property for the Customer entity, representing the Customers table in the database
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<OrderDetail> OrderDetails { get; set; } = null!;

        // Override the OnConfiguring method to configure the database connection
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            IConfiguration config = new ConfigurationBuilder()
                .AddUserSecrets<ContosoPizzaContext>()
                .Build();

            string? connectionString =
                config.GetConnectionString("ContosoPizza");


            // Use the SQL Server provider with the specified connection string from the user secrets configuration
            optionsBuilder.UseSqlServer(connectionString);  
        }
    }
}
