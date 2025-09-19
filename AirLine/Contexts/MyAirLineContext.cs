using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AirLine.Models;
using Microsoft.EntityFrameworkCore;

namespace AirLine.Contexts
{
    internal class MyAirLineContext : DbContext
    {
        public MyAirLineContext() : base()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-R9G3NE4;Database=MyAirLineDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region AirlinePhone
            modelBuilder.Entity<AirlinePhone>()
                .HasKey(ap => new { ap.AL_Id, ap.Phone });

            modelBuilder.Entity<AirlinePhone>()
                .HasOne(ap => ap.Airline)
                .WithMany(a => a.Phones)
                .HasForeignKey(ap => ap.AL_Id)
                .OnDelete(DeleteBehavior.Cascade);
            #endregion

            #region Aircraft => Airline
            modelBuilder.Entity<Aircraft>()
                .HasOne(a => a.Airline)
                .WithMany(al => al.Aircrafts)
                .HasForeignKey(a => a.AL_Id)
                .OnDelete(DeleteBehavior.Restrict);
            #endregion

            #region Employee => Airline
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Airline)
                .WithMany(al => al.Employees)
                .HasForeignKey(e => e.AL_Id)
                .OnDelete(DeleteBehavior.Restrict);
            #endregion

            #region Transaction => Airline
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Airline)
                .WithMany(al => al.Transactions)
                .HasForeignKey(t => t.AL_Id)
                .OnDelete(DeleteBehavior.Restrict);
            #endregion

            #region Employee => Qualifications
            modelBuilder.Entity<EmpQualification>()
                .HasOne(q => q.Employee)
                .WithMany(e => e.Qualifications)
                .HasForeignKey(q => q.Emp_Id)
                .OnDelete(DeleteBehavior.Cascade);
            #endregion

            #region AircraftRoute => Aircraft
            modelBuilder.Entity<AircraftRoute>()
                .HasOne(ar => ar.Aircraft)
                .WithMany(a => a.AircraftRoutes)
                .HasForeignKey(ar => ar.AC_Id)
                .OnDelete(DeleteBehavior.Cascade);
            #endregion

            #region AircraftRoute => Route
            modelBuilder.Entity<AircraftRoute>()
                .HasOne(ar => ar.Route)
                .WithMany(r => r.AircraftRoutes)
                .HasForeignKey(ar => ar.Route_Id)
                .OnDelete(DeleteBehavior.Cascade);
            #endregion

            #region Indexes
            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Name);
            #endregion
        }



        public DbSet<Airline> Airlines { get; set; }
        public DbSet<AirlinePhone> AirlinePhones { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmpQualification> EmpQualifications { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<AircraftRoute> AircraftRoutes { get; set; }
    }

}
