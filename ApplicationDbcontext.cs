using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using CollegeManagmentSystem.Models;

namespace CollegeManagmentSystem
{
    public class ApplicationDbcontext: DbContext 
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            //connection to database
            options.UseSqlServer(" Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog=CollegeManagmentSystem; Integrated Security=true; TrustServerCertificate=True ");
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Hostel> Hostels { get; set; }
        public DbSet<Student> students { get; set; }
        public DbSet<Subject> subjects { get; set; }
        
        public DbSet<Student_Course>student_Courses { get; set; }

  













    }
}
