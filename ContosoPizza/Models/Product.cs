using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ContosoPizza.Models
{
    public class Product // Class as entity for the product table database
    {
        [Key] // Attribute to specify that id property is the primary key of the entity product
        public int Id { get; set; } // Property

        public string Name { get; set; } = null!; // Property to represent the name of the product, with a non-nullable string type and a default value of null

        [Column(TypeName = "decimal(6,2)")] // Property is a decimal with total 6 digits and 2 decimal places for column type in the database

        public decimal Price { get; set; }
    }
}
