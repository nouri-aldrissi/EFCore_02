using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Models
{
    internal class Prop_Owner
    {
        
        public int Own_Id { get; set; }

        public Owner Owner { get; set; } = null!;
        public int Prop_Id { get; set; }

        public Property Property { get; set; } = null!;
        public decimal Precent { get; set; }

    }
}
