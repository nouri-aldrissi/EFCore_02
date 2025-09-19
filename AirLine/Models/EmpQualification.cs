using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirLine.Models
{
    internal class EmpQualification
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Employee))]
        public int Emp_Id { get; set; }
        public Employee Employee { get; set; } = null!;
        public string Qualification { get; set; } = null!;
    }
}
