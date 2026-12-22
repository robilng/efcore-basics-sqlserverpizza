using ContosoPizza.Data;
using ContosoPizza.Models;
using ContosoPizza.Operations;
using System.Buffers;

//CREATE
//new Create().Product("Hawaii", 100.0m);
//new Create().Customer("John", "Doe", "123 Main St", "555-1234", "john.doe@example.com", new Order { OrderPlaced = DateTime.Now, OrderFullfilled = null });


//READ
//new Read().Product(10.00m);
new Read().Customer(1);

//UPDATE
//new Update().Product("Margherita", 12.99m);

//DELETE
//new Delete().Product("Margherita");