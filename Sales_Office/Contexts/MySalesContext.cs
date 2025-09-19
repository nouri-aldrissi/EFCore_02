using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Sales.Models;

namespace Sales.Contexts
{
    internal class MySalesContext : DbContext
    {
        public MySalesContext() : base()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-R9G3NE4;Database=MySalesDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Prop_Owner>().HasKey(po => new { po.Own_Id, po.Prop_Id });
            modelBuilder.Entity<Prop_Owner>()
                        .HasOne(po => po.Owner)
                        .WithMany(o => o.Prop_Owners)
                        .HasForeignKey(po => po.Own_Id);
            modelBuilder.Entity<Prop_Owner>()
                        .HasOne(po => po.Property)
                        .WithMany(p => p.Prop_Owners)
                        .HasForeignKey(po => po.Prop_Id);
        }
      
        public DbSet<Sales_Office> Sales_Offices { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<Owner> Owners { get; set; }
        public DbSet<Prop_Owner> Prop_Owners { get; set; }
    }
}
