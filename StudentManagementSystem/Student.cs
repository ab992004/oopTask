using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    internal class Student
    {
        static int cnt = 0;
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public List<Course> Courses;
        public Student(string name = "Unknown Student", int age = 0)
        {
            StudentId = cnt++;
            Name = name;
            Age = age;
            Courses = new List<Course>();
        }
        public void Enroll(Course course)
        {
            if (!Courses.Contains(course))
            {
                Courses.Add(course);
                Console.WriteLine("Student enrolled in course successfully.");
            }
            else
            { 
                Console.WriteLine("Student already enrolled in this course");
            }

        }
        public string PrintDetails()
        {
            return $"Course id: {StudentId}, Name: {Name}, Age: {Age}";
        }
        public bool IsEnrolled(Course course)
        {
            return Courses.Contains(course);
        }
    }
}
