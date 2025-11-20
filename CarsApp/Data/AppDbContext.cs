using CarsApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarsApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Car> Cars => Set<Car>();
        public DbSet<Brand> Brands => Set<Brand>();
        public DbSet<Models.Color> Colors => Set<Models.Color>();

        protected override void OnConfiguring(DbContextOptionsBuilder opt)
            => opt.UseSqlite("Data Source=cars.db");

        public static void EnsureDb()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            if (!db.Brands.Any())
            {
                db.Brands.AddRange(
                    new Brand { Name = "BMW" },
                    new Brand { Name = "Audi" }
                );
                db.SaveChanges();
            }

            if (!db.Colors.Any())
            {
                db.Colors.AddRange(
                    new Models.Color { Name = "Black" },
                    new Models.Color { Name = "White" }
                );
                db.SaveChanges();
            }
        }
    }
}
