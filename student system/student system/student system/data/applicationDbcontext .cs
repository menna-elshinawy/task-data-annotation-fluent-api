using Microsoft.EntityFrameworkCore;
using student_system.modals;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace student_system.data
{
    internal class applicationDbcontext : DbContext
    {
        public DbSet<students> students {  get; set; }
        public DbSet<course> courses { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Homework> Homeworks { get; set; }
        public DbSet<StudentCourse> studentCourses { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source =.; initial catalog = studentsystem; Integrated Security = True; Connect Timeout = 30; Encrypt = True; Trust Server Certificate=true");

        }
    }
}
