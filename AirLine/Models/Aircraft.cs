using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirLine.Models
{
    internal class Aircraft
    {
        [Key]
        public int Id { get; set; }
        public int Capacity { get; set; }
        public string? Model { get; set; }
        public string? Maj_pilot { get; set; }
        public string? Assistant { get; set; }
        public string? Host1 { get; set; }
        public string? Host2 { get; set; }

        [ForeignKey(nameof(Airline))]
        public int AL_Id { get; set; }
        public Airline Airline { get; set; } = null!;
        public ICollection<AircraftRoute> AircraftRoutes { get; set; } = new HashSet<AircraftRoute>();
    }
}
