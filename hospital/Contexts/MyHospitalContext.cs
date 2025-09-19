using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using hospital.Models;
namespace hospital.Contexts
{
    internal class MyHospitalContext : DbContext
    {
        public MyHospitalContext() : base()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-R9G3NE4;Database=MyHospitalDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Patient_Con

            modelBuilder.Entity<Patient_Con>()
                .HasKey(pc => new { pc.Con_Id, pc.Pat_Id });

            modelBuilder.Entity<Patient_Con>()
                .HasOne(pc => pc.Consultant)
                .WithMany(c => c.Patient_Cons)
                .HasForeignKey(pc => pc.Con_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Patient_Con>()
                .HasOne(pc => pc.Patient)
                .WithMany(p => p.Patient_Cons)
                .HasForeignKey(pc => pc.Pat_Id)
                .OnDelete(DeleteBehavior.Restrict);

            #endregion
            modelBuilder.Entity<Nurse>()
                        .HasOne(n => n.Ward)
                        .WithMany(w => w.Nurses)
                        .HasForeignKey(n => n.Ward_Id)
                        .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Nurse_Drug_Patient>()
                       .HasOne(ndp => ndp.Nurse)
                       .WithMany()
                       .HasForeignKey(ndp => ndp.Nur_Num)
                       .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Nurse_Drug_Patient>()
                .HasOne(ndp => ndp.Drugs)
                .WithMany()
                .HasForeignKey(ndp => ndp.Druf_Cod)
                .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<Nurse_Drug_Patient>()
                .HasOne(ndp => ndp.Patient)
                .WithMany()
                .HasForeignKey(ndp => ndp.Pat_Id)
                .OnDelete(DeleteBehavior.Restrict); 
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Ward> Wards { get; set; }
        public DbSet<Nurse> Nurses { get; set; }
        public DbSet<Consultant> Consultants { get; set; }
        public DbSet<Patient_Con> Patient_Cons { get; set; }
        public DbSet<Drugs> Drugs { get; set; }
        public DbSet<Drug_Brand> Drug_Brands { get; set; }
        public DbSet<Nurse_Drug_Patient> Nurse_Drug_Patients { get; set; }



    }
}
