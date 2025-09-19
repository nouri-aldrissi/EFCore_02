using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospital.Models
{
    internal class Consultant
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Patient_Con> Patient_Cons { get; set; } = new HashSet<Patient_Con>();

    }
}
