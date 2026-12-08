using Microsoft.EntityFrameworkCore;
using Sales_Database.modals;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sales_Database.data
{
    internal class SalesContext : DbContext
    {
        public DbSet<Product>products { get; set; }
        public DbSet<Customer>customers { get; set; }
        public DbSet<Store>stores { get; set; }
        public DbSet<Sale> sales { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source =.;initial catalog = Sales Database; Integrated Security = True; Connect Timeout = 30; Encrypt = True; Trust Server Certificate = True; Application Intent = ReadWrite; Multi Subnet Failover = False; Command Timeout = 30");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>()
                .Property("Name")
                .HasMaxLength(50);

            modelBuilder.Entity<Product>()
                .Property("Description")
                .HasDefaultValue("No description")
                .HasMaxLength (250);

            modelBuilder.Entity<Customer>()
            .Property("Name")
            .HasMaxLength (50);
            modelBuilder.Entity<Store>()
                .Property("Name")
                .HasMaxLength(80);

            modelBuilder.Entity<Sale>()
                .Property("Date")
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
