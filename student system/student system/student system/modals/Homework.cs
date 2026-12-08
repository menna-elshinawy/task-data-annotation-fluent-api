using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace student_system.modals
{
    public enum ContentType
    {
        Application,
        Pdf,
        Zip
    }
    internal class Homework
    {
        public int HomeworkId { get; set; }
        [Unicode(false)]
        [Url]
        public string Content { get; set; }
        public ContentType ContentType {  get; set; }
        public DateTime SubmissionTime { get; set; }
        [ForeignKey(nameof(StudentId))]
        public int StudentId { get; set; }
        public students students { get; set; }
        [ForeignKey(nameof (CourseId))]
        public int CourseId { get; set; }
        public course course { get; set; }
    }
}
