using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace student_system.modals
{
    internal class course
    {
        public int CourseId {  get; set; }
        [MaxLength(80)]
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        public ICollection<Resource> Resources { get; set; }
        public ICollection<StudentCourse> students { get; set; }
        public ICollection<Homework> Homework { get; set; }   

    }
}
