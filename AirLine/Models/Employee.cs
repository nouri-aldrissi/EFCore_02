using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirLine.Models
{
    internal class Employee
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Address { get; set; }

        public string? Gender { get; set; }

        public string? Position { get; set; }

       
        public int? BD_Year { get; set; }
        public int? BD_Month { get; set; }
        public int? BD_Day { get; set; }

        [ForeignKey(nameof(Airline))]
        public int AL_Id { get; set; }
        public Airline Airline { get; set; } = null!;

        public ICollection<EmpQualification> Qualifications { get; set; } = new HashSet<EmpQualification>();
    }
}
