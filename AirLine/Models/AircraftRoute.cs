using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirLine.Models
{
    internal class AircraftRoute
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey(nameof(Aircraft))]
        public int AC_Id { get; set; }
        public Aircraft Aircraft { get; set; } = null!;
        [ForeignKey(nameof(Route))]
        public int Route_Id { get; set; }
        public Route Route { get; set; } = null!;

        public DateTime? Departure { get; set; }
        public int? Num_Of_Pass { get; set; }
        public decimal? Price { get; set; }
        public DateTime? Arrival { get; set; }
    }
}
