using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Models
{
    internal class Sales_Office
    {
        [Key]
        public int Number { get; set; }
        public string? Location { get; set; }

        [ForeignKey(nameof(Employee))]
        public int Emp_id { get; set; }
        public ICollection<Employee> Employees { get; set; } = new HashSet<Employee>();
        public ICollection<Property> Properties { get; set; } = new HashSet<Property>(); // Navigation property 

    }
}
