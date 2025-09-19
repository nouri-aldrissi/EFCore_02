using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospital.Models
{
    internal class Patient_Con
    {
        [ForeignKey(nameof(Consultant))]
        public int Con_Id { get; set; }
        public Consultant Consultant { get; set; } = null!;
        [ForeignKey(nameof(Patient))]
        public int Pat_Id { get; set; }
        public Patient Patient { get; set; } = null!;
    }
}
