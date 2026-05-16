using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CollegeManagmentSystem.Models
{
    public class Subject
    {
        [Key]
        public int Subject_Id { get; set; }

        [Required]
        public string Subject_name { get; set; }

        public Faculty Faculty { get; set; }

        [ForeignKey("Faculty")]
        public int F_Id { get; set; }

    }
}
