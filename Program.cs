using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;

namespace EF_Seed_AllInOne
{
    public class Firm
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Employee> Employees { get; set; }
    }

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int FirmId { get; set; }
        public Firm Firm { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
    public class AppDbContext : DbContext
    {
        public DbSet<Firm> Firms { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=AcademyDB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Firm>().HasData(
                new Firm { Id = 1, Name = "TechCorp" },
                new Firm { Id = 2, Name = "SoftGroup" }
            );
            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, Name = "Ivan", FirmId = 1 },
                new Employee { Id = 2, Name = "Oleg", FirmId = 1 },
                new Employee { Id = 3, Name = "Anna", FirmId = 1 },
                new Employee { Id = 4, Name = "Maria", FirmId = 1 },

                new Employee { Id = 5, Name = "John", FirmId = 2 },
                new Employee { Id = 6, Name = "Kate", FirmId = 2 },
                new Employee { Id = 7, Name = "Mike", FirmId = 2 },
                new Employee { Id = 8, Name = "Sara", FirmId = 2 }
            );
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Price = 1000 },
                new Product { Id = 2, Name = "Phone", Price = 600 },
                new Product { Id = 3, Name = "Tablet", Price = 400 },
                new Product { Id = 4, Name = "Monitor", Price = 300 },
                new Product { Id = 5, Name = "Keyboard", Price = 50 }
            );
        }
    }
    class Program
    {
        static void Main()
        {
            using (var db = new AppDbContext())
            {
                db.Database.Migrate(); 

                Console.WriteLine("=== ДАННЫЕ В БД ===");
                Console.WriteLine($"Firms: {db.Firms.Count()}");
                Console.WriteLine($"Employees: {db.Employees.Count()}");
                Console.WriteLine($"Products: {db.Products.Count()}");

                Console.WriteLine("\n=== СПИСОК ФИРМ И СОТРУДНИКОВ ===");

                var firms = db.Firms.Include(f => f.Employees).ToList();

                foreach (var firm in firms)
                {
                    Console.WriteLine($"\n{firm.Name}:");

                    foreach (var emp in firm.Employees)
                    {
                        Console.WriteLine($" - {emp.Name}");
                    }
                }
            }
        }
    }
}