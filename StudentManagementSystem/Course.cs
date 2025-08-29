using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    internal class Course
    {
        static int cnt = 0;
        public Course(Instructor instructor, string title = "Untitled Course")
        {
            CourseId = cnt++;
            Title = title;
            Instructor = instructor;
        }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public Instructor Instructor { get; set; }
        public string PrintDetails()
        {
            return $"Course id: {CourseId}, Title: {Title}, Instructor: {Instructor.Name}";
        }
    }
}
