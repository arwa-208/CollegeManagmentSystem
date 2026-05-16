using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CollegeManagmentSystem.Models
{
    public class Faculty
    {
        [Key]
        public int F_Id { get; set; }

        [Required]
        public string F_Name { get; set; }

        [Required]
        public string Department { get; set; }

        [Required]
        public string DepartmentName { get; set; }

        [Required]
        public int Salary { get; set; } 

        public virtual ICollection<Subject> Subjects { get; set; }

        public virtual ICollection<Student> Students { get; set; }

        public Department department { get; set; }

        [ForeignKey("department")]
        public int Department_Id { get; set; }

    }
}
