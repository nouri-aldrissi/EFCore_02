using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace musician.Models
{
    internal class Mus_Song
    {
        public int Mus_Id { get; set; }
        public Musician Musician { get; set; }
        public string Song_Tittle { get; set; }
        public Song Song { get; set; }
    }
}
