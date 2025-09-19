using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace musician.Models
{
    internal class Mus_Instrument
    {
        public int Mus_Id { get; set; }
        public Musician Musician { get; set; } = null!;

        public string Inst_Name { get; set; }
        public Instrument Instrument { get; set; } = null!;
    }
}
