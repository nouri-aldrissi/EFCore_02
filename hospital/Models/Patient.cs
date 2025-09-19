using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospital.Models
{
    internal class Patient
    {
        [Key]   
        public int Id { get; set; }
        public string Name { get; set; }
        
        public DateTime DOB { get; set; }

        [ForeignKey(nameof(Ward))]
        public int Ward_Id { get; set; }
        public Ward Ward { get; set; }

        [ForeignKey(nameof(Consultant))]
        public int Con_Id { get; set; }
        public Consultant Consultant { get; set; }

        public ICollection<Patient_Con> Patient_Cons { get; set; } = new HashSet<Patient_Con>();
    }
}
