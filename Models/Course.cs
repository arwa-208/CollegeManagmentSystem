using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CollegeManagmentSystem.Models
{
    public class Course
    {
        [Key]
        public int Course_Id { get; set; }

        [Required]
        public string Course_Name { get; set; }

        [Required]
        public int Duration { get; set; }

        public Department Department { get; set; }

        [ForeignKey("Department")]
        public int Department_Id { get; set; }

        public virtual ICollection<Student_Course> Students { get; set; }

    }
}
