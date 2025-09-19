using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace hospital.Models
{
    [PrimaryKey(nameof(Pat_Id), nameof(Date), nameof(Time))]
    internal class Nurse_Drug_Patient
    {
        [ForeignKey(nameof(Nurse))]
        public int Nur_Num { get; set; }
        public Nurse Nurse { get; set; } = null!;
        [ForeignKey(nameof(Drugs))]
        public int Druf_Cod { get; set; }
        public Drugs Drugs { get; set; } = null!;

        [ForeignKey(nameof(Patient))]
        public int Pat_Id { get; set; }
        public Patient Patient { get; set; } = null!;

        public DateTime Date { get; set; }
        public TimeOnly Time { get; set; }
        public string Dosage { get; set; }


    }
}
