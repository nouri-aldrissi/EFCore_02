using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public int Age { get; set; }

        public ICollection<CourseStudent> courseStudents  { get; set; } = new HashSet<CourseStudent>();

    }
}
