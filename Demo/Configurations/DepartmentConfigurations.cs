using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo.Configurations
{
    internal class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            // تعيين المفتاح الأساسي
            builder.HasKey(d => d.DeptId);

            // تعيين اسم الجدول و السكيمة
            builder.ToTable("Departments", "Sales");

            // خصائص DeptName
            builder.Property(d => d.DeptName)
                   .HasColumnName("DepartmentsName")
                   .HasColumnType("nvarchar")
                   .HasMaxLength(20)
                   .IsRequired(false)
                   .HasDefaultValue("HR");

            // خصائص DateOfCreation
            builder.Property(d => d.DateOfCreation)
                   .HasColumnType("date")
                   .HasDefaultValueSql("GETDATE()");

            // تجاهل الخاصية Serial
            builder.Ignore(d => d.Serial);
        }
    }
}
