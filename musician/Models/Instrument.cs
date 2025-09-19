using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace musician.Models
{
    internal class Instrument
    {
        [Key]
        public string Name { get; set; }
        public int Key { get; set; }

        public ICollection<Mus_Instrument> Mus_Instruments { get; set; } = new HashSet<Mus_Instrument>();
    }
}
