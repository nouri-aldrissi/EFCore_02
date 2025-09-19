using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospital.Models
{
    internal class Ward
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        [ForeignKey(nameof(Nurse))]
        public int Nurse_Num { get; set; }
        public Nurse Nurse { get; set; } = null!;
        public ICollection<Nurse> Nurses { get; set; } = new HashSet<Nurse>();
    }
}




