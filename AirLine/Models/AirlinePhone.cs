using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirLine.Models
{
    internal class AirlinePhone
    {
        [ForeignKey(nameof(Airline))]
        public int AL_Id { get; set; }
        public string Phone { get; set; } = null!;

        public Airline Airline { get; set; } = null!;
    }
}
