using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales.Models
{
    internal class Property
    {
        [Key]
        public int Id { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Code { get; set; }

        [ForeignKey(nameof(SalesOffice))]
        public int Off_Number { get; set; }
        public Sales_Office SalesOffice { get; set; } = null!;
        public ICollection<Prop_Owner> Prop_Owners { get; set; } = new HashSet<Prop_Owner>();

    }
}
