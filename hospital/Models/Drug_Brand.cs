using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace hospital.Models
{
    [PrimaryKey(nameof(Code), nameof(Brand))]   
    internal class Drug_Brand
    {
        [ForeignKey(nameof(drugs))]
        public int Code { get; set; }
        public Drugs drugs { get; set; } = null!;
        public string Brand { get; set; }
    }
}
