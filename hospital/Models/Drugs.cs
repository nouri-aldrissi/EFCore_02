using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospital.Models
{
    internal class Drugs
    {
        [Key]
        public int Code { get; set; }
        public string Dosage { get; set; }
    }
}
