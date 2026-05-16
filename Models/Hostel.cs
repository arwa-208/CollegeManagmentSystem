using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CollegeManagmentSystem.Models
{
    public class Hostel
    {
        [Key]
        public int Hostel_Id { get; set; }

        [Required]
        public string Hostel_Name { get; set; }

        [Required]
        public string No_of_seat { get; set; }

        public virtual ICollection<Student> Students { get; set; }
    }
}
