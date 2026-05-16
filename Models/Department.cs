using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CollegeManagmentSystem.Models
{
    public class Department
    {
        [Key]
        public int Department_Id { get; set; }

        [Required]
        public int D_Name { get; set; }

        public virtual ICollection<Course> Courses { get; set; }

        public virtual ICollection<Faculty> Faculties { get; set; }

        public virtual ICollection<Exam> Exams { get; set; }


    }
}
