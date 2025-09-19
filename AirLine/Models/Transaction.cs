using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirLine.Models
{
    internal class Transaction
    {
        [Key]
        public int Id { get; set; }
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        [ForeignKey(nameof(Airline))]
        public int AL_Id { get; set; }
        public Airline Airline { get; set; } = null!;
    }
}
