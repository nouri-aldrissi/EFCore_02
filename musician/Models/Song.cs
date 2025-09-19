using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace musician.Models
{
    internal class Song
    {
        [Key]
        public string Tittle { get; set; } 
        public string Author { get; set; }

        public ICollection<Album_Song> Album_Songs { get; set; } = new HashSet<Album_Song>();
        public ICollection<Mus_Song> Mus_Songs { get; set; } = new HashSet<Mus_Song>();
    }
}
