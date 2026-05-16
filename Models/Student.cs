using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CollegeManagmentSystem.Models
{
    public class Student
    {
        [Key]
        public int S_Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int phone_NO { get; set; }

        [Required]
        public DateTime DOB { get; set; }

        [Required]
        public int age { get; set; }

        [Required]
        public string Address { get; set; }

        public Faculty Faculty { get; set; }

        [ForeignKey("Faculty")]
        public int F_Id { get; set; }

        public Hostel Hostel { get; set; }

        [ForeignKey("Hostel")]
        public int Hostel_Id { get; set; }

        public virtual ICollection<Student_Course> Courses { get; set; }



    }
}
