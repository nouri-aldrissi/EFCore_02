using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace musician.Models
{
    internal class Musician
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Ph_Number { get; set; }
        public string City { get; set; }
        public string Street { get; set; }

        public ICollection<Mus_Instrument> Mus_Instruments { get; set; } = new HashSet<Mus_Instrument>();
        public ICollection<Mus_Song> Mus_Songs { get; set; } = new HashSet<Mus_Song>();
    }
}
