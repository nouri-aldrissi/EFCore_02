using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirLine.Models
{
    internal class Airline
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Address { get; set; }
        public string? ContactPerson { get; set; }

        // Navigation
        public ICollection<AirlinePhone> Phones { get; set; } = new HashSet<AirlinePhone>();
        public ICollection<Aircraft> Aircrafts { get; set; } = new HashSet<Aircraft>();
        public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();
        public ICollection<Employee> Employees { get; set; } = new HashSet<Employee>();
    }
}
