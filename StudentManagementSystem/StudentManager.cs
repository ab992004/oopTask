using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    internal class StudentManager
    {
        public List<Student> Students;
        public List<Course> Courses;
        public List<Instructor> Instructors;
        public StudentManager()
        {
            Students = new List<Student>();
            Courses = new List<Course>();
            Instructors = new List<Instructor>();
        }
        public bool AddStudent(Student student)
        {
            Students.Add(student);
            return true;
        }
        public bool AddCourse(Course course)
        {
            Courses.Add(course);
            return true;
        }
        public bool AddInstructor(Instructor instructor)
        {
            Instructors.Add(instructor);
            return true;
        }
        public Student FindStudent(int studentId)
        {
            foreach (var student in Students)
            {
                if (student.StudentId == studentId)
                {
                    return student;
                }
            }
            return null;
        }
        public Student FindStudent(string StudentName)
        {
            foreach (var student in Students)
            {
                if (student.Name == StudentName)
                {
                    return student;
                }
            }
            return null;
        }

        public Course FindCourse(int courseId)
        {
            foreach (var course in Courses)
            {
                if (course.CourseId == courseId)
                {
                    return course;
                }
            }
            return null;
        }
        public Course FindCourse(string Title)
        {
            foreach (var course in Courses)
            {
                if (course.Title == Title)
                {
                    return course;
                }
            }
            return null;
        }

        public Instructor FindInstructor(int instructorId)
        {
            foreach (var instructor in Instructors)
            {
                if (instructor.InstructorId == instructorId)
                {
                    return instructor;
                }
            }
            return null;
        }
        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Course course = FindCourse(courseId);
            Student student = FindStudent(studentId);
            if (course != null && student != null)
            {
                student.Enroll(course);
                return true;
            }
            return false;
        }

    }
}
