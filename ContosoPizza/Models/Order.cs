using System;
using System.Collections.Generic;
using System.Text;

namespace ContosoPizza.Models
{
    public class Order // one-to-many relationship between Customer and Order entities
    {
        public int Id { get; set; }
        public DateTime OrderPlaced { get; set; }
        public DateTime? OrderFullfilled { get; set; } // nullable DateTime property
        public Customer Customer { get; set; } = null!; 
        public ICollection<OrderDetail> OrderDetails { get; set; } = null!;
    }
}
