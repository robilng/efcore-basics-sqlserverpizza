# Entity Framework Core Basics

A simple C# project to practice database management, CRUD operations, LINQ queries, and database relationships using Entity Framework Core and SQL Server.

## 🚀 Features

- Connect to a SQL Server database
- Create products
- Read products
- Update products
- Delete products
- LINQ queries

## 🛠 Technologies

- [Visual Studio](https://visualstudio.microsoft.com/)
- [C#](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [.NET 10](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [SQLServer](https://www.microsoft.com/de-ch/sql-server)

## 📦 Nuget Packages

- [EF Core SQL Server](https://learn.microsoft.com/de-de/ef/core/providers/sql-server/?tabs=dotnet-core-cli%2Csqlserver)
- [EF Core Design](https://learn.microsoft.com/de-de/dotnet/api/microsoft.entityframeworkcore.design?view=efcore-10.0)
- [EF Core Tools](https://learn.microsoft.com/en-us/ef/core/cli/powershell)


## 🔄 CRUD Operations

| Operation | Description | EF Core Method |
|---|---|---|
| Create | Add a new product | `Add()` |
| Read | Retrieve products | `ToList()`, `FirstOrDefault()` |
| Update | Modify an existing product | Modify properties |
| Delete | Remove a product | `Remove()` |

## ▶️ Run Project

Open the solution in Visual Studio.

To run the application:

1. Configure the database connection using User Secrets.
2. Make sure SQL Server LocalDB is available.
3. Build the solution.
4. Start the application.

## 👨‍💻 Learning Goals

This project was created to practice:

- Entity Framework Core fundamentals
- DbContext and DbSet
- Database connections
- Connection Strings and User Secrets
- CRUD operations
- LINQ Query Syntax and Method Syntax
- Data Annotations and Fluent API


## 🎯 Next Steps
- Implement Order, OrderDetail and Customer Entities
- Implement Relationships with Primary- and Foreign Key