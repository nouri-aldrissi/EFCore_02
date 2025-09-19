using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Models
{
    internal class Employee
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }

        [ForeignKey(nameof(Sales_Office))]
        public int Off_Number { get; set; }
        public Sales_Office? Sales_Office { get; set; }


    }
}
