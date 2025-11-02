using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace u24782646_HW03.Models
{
    public class BikeStoresContext : DbContext
    {
        public BikeStoresContext() : base("BikeStoresContext") { }

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Staff> Staffs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // EF will respect [Table]/[Column] attributes. No cascade rules changed.
            base.OnModelCreating(modelBuilder);
        }
    }
}