using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace student_system.modals
{
    internal class students
    {
        [Key]
        public int studentid {  get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        public DateTime? birthday { get; set; }
        [StringLength(10)]
        [Unicode(false)]
        public string? Phonenumber {  get; set; }
        public DateTime RegisteredOn { get; set; }
        public ICollection<StudentCourse> courses { get; set; }
        public ICollection<Homework> homeworks { get; set; }
    }
}
