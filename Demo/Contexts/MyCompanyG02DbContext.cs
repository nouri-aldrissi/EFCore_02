using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Demo.Models;
namespace Demo.Contexts
{
    //Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 9.0.9

    internal class MyCompanyG02DbContext : DbContext
    {
        public MyCompanyG02DbContext() : base()
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer("Data Source=DESKTOP-R9G3NE4;Initial Catalog=ITI;User ID=Nouri;Password=2020;TrustServerCertificate=True");
            optionsBuilder.UseSqlServer("Server=DESKTOP-R9G3NE4;Database=MyCompanyG02DbNouri;Trusted_Connection=True;TrustServerCertificate=True");
        }
        //Migrations Commands (Install-Package Microsoft.EntityFrameworkCore.Tools -Version 9.0.9)
        //Add-Migration InitialCreate -Context MyCompanyG02DbContext
        //Update-Database -Context MyCompanyG02DbContext
        //Remove-Migration -Context MyCompanyG02DbContext
        //Script-Migration -Context MyCompanyG02DbContext
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration<Employee>(new Configurations.EmployeeConfigurations());
            //modelBuilder.ApplyConfiguration<Department>(new Configurations.DepartmentConfigurations());
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyCompanyG02DbContext).Assembly);

            modelBuilder.Entity<Employee>()
                .HasOne(E => E.DepartmentEmployee).WithOne(D => D.Manger)
                .HasForeignKey<Department>(D => D.MangerEmpId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();



            //modelBuilder.Entity<Department>()
            //    .HasOne(D => D.Manger).WithOne(E => E.DepartmentEmployee)
            //    .HasForeignKey<Department>(D => D.MangerEmpId)
            //    .OnDelete(DeleteBehavior.SetNull)
            //    .IsRequired(false);

            //modelBuilder.Entity<Employee>().HasOne(Department).


            //modelBuilder.Entity<Employee>()
            //    .HasOne(e => e.DepartmentEmployee) // Each Employee has one Department
            //    .WithMany(d => d.Employees) // Each Department has many Employees
            //    .HasForeignKey(e => e.EmployeeDepartmentId) // Foreign key in Employee entity
            //    .OnDelete(DeleteBehavior.NoAction); // Cascade delete behavior

            //modelBuilder.Entity<Department>()
            //    .HasMany(d => d.Employees) // Each Department has many Employees
            //    .WithOne(e => e.DepartmentEmployee) // Each Employee has one Department
            //    .HasForeignKey(e => e.EmployeeDepartmentId) // Foreign key in Employee entity
            //    .OnDelete(DeleteBehavior.Cascade); // Cascade delete behavior

            //modelBuilder.Entity<Student>()
            //    .HasMany(s => s.Courses)
            //    .WithMany(c => c.Students)
            //    .UsingEntity();

            modelBuilder.Entity<CourseStudent>()
           .HasKey(cs => new { cs.CourseId, cs.StudentId });

        }
        public DbSet<Employee> Employees { get; set; }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }



    }

}
