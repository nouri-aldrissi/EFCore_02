using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Assignment.Models
{
    [PrimaryKey(nameof(stud_ID), nameof(Course_ID))]
    internal class Stud_Course
    {

        [ForeignKey(nameof(Student))]
        public int stud_ID { get; set; }

        [InverseProperty(nameof(Student.Stud_Courses))]
        public Student Student { get; set; } = null!;
        [ForeignKey(nameof(Course))]
        public int Course_ID { get; set; }
        [InverseProperty(nameof(Course.Stud_Courses))]
        public Course Course { get; set; } = null!;

        public double Grade { get; set; }
       
    }
}
