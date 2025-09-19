using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Models
{
    internal class Owner
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }

        public ICollection<Prop_Owner> Prop_Owners { get; set; } = new HashSet<Prop_Owner>();
    }
}
