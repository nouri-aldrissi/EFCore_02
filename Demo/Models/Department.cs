using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Department
    {
        public int DeptId { get; set; }

        public string DeptName { get; set; }

        public DateTime DateOfCreation { get; set; }

        public int Serial { get; set; }

        //[ForeignKey("Manger")]
        //[ForeignKey(nameof(Manger))]
        public int MangerEmpId { get; set; }

        public Employee Manger { get; set; } = null!;

        public ICollection<Employee> Employees { get; set; } // Navigation Property [Many]
            = new HashSet<Employee>();

    }
}
