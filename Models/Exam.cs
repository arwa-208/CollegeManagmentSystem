using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CollegeManagmentSystem.Models
{
    public class Exam
    {
        [Key]
        public int Exam_Id { get; set; }

        [Required]
        public string Exam_code { get; set; }

        [Required]
        public DateTime time { get; set; }

        [Required]
        public int room { get; set; }

        [Required]
        public DateTime date { get; set; }

        public Department department { get; set; }

        [ForeignKey("department")]
        public int Department_Id { get; set; }




    }
}
