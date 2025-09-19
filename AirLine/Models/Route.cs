using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirLine.Models
{
    internal class Route
    {
        [Key]
        public int Id { get; set; }
        public double? Distance { get; set; }
        public string? Destination { get; set; }
        public string? Origin { get; set; }
        public string? Classification { get; set; }

        // Navigation
        public ICollection<AircraftRoute> AircraftRoutes { get; set; } = new HashSet<AircraftRoute>();
    }
}
