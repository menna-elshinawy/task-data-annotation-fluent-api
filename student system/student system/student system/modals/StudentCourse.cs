using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace student_system.modals
{
    [PrimaryKey("StudentId", "CourseId")]
    internal class StudentCourse
    {
        [ForeignKey(nameof(StudentId))]
        public int StudentId { get; set; }
        public students students { get; set; }
        [ForeignKey(nameof(CourseId))]
        public int CourseId { get; set; }
        public course course { get; set; }
    }
}
