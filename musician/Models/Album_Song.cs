using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace musician.Models
{
    internal class Album_Song
    {
        public int Album_Id { get; set; }
        public Album Album { get; set; }

        public string Song_Tittle { get; set; } 
        public Song Song { get; set; } = null!;
    }
}
