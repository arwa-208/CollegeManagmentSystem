using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CollegeManagmentSystem.Models
{
    [PrimaryKey(nameof(S_ID),nameof(Course_ID))]
    public class Student_Course
    {
        // FK 1 → points to Student
        [ForeignKey("Student")]
        public int S_ID { get; set; }
        public virtual Student Student { get; set; }

        // FK 2 → points to Course
        [ForeignKey("Course")]
        public int Course_ID { get;set; }
        public virtual Course Course { get; set; }



    }
}
