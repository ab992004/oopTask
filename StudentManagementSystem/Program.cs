namespace StudentManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student;
            Instructor instructor;
            Course course;
            int StudentId, CourseId, InstructorId, Age, choice;
            string StudentName, InstructorName,specialization, title;


            bool flag = true;
            int n;
            StudentManager studentManager = new StudentManager();
            do
            {
                Console.WriteLine("┌──────────────────────────────────────────────┐\n" +
                                  "│  1. Add Student                              │\n" +
                                  "│  2. Add Instructor                           │\n" +
                                  "│  3. Add Course                               │\n" +
                                  "│  4. Enroll Student in Course                 │\n" +
                                  "│  5. Show All Students                        │\n" +
                                  "│  6. Show All Courses                         │\n" +
                                  "│  7. Show All Instructors                     │\n" +
                                  "│  8. Find the student by ID or Name           │\n" +
                                  "│  9. Find the course by ID or Name            │\n" +
                                  "│ 10. Exit                                     │\n" +
                                  "│ 11. Check if the student enrolled in course  │\n" +
                                  "│ 12. Return the instructor name by course     │\n" +
                                  "└──────────────────────────────────────────────┘"
                                  );


                n = Convert.ToInt32(Console.ReadLine());
                switch (n)
                {
                    case 1:
                        Console.Write("Enter student name: ");
                        StudentName = Console.ReadLine();
                        Console.Write("Enter student age: ");
                        Age = Convert.ToInt32(Console.ReadLine());
                        student = new Student(StudentName, Age);
                        studentManager.AddStudent(student);
                        break;
                    case 2:
                        Console.Write("Enter instructor name: ");
                        InstructorName = Console.ReadLine();
                        Console.Write("Enter instructor specialization: ");
                        specialization = Console.ReadLine();
                        instructor = new Instructor(InstructorName, specialization);
                        studentManager.AddInstructor(instructor);
                        break;
                    case 3:
                        Console.Write("Enter course title: ");
                        title = Console.ReadLine();
                        Console.Write("Enter the Instructor ID: ");
                        InstructorId = Convert.ToInt32(Console.ReadLine());
                        Instructor instr = studentManager.FindInstructor(InstructorId);
                        if (instr != null)
                        {
                            course = new Course(instr, title);
                            Console.WriteLine("Course added successfully");
                            studentManager.AddCourse(course);
                        }
                        else
                        {
                            Console.WriteLine("There is no Instructor with this id");
                        }
                            break;     
                    case 4:
                        Console.Write("Enter student ID: ");
                        StudentId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter course ID: ");
                        CourseId = Convert.ToInt32(Console.ReadLine());
                        if (!studentManager.EnrollStudentInCourse(StudentId, CourseId)) 
                        {
                            Console.WriteLine("Enrollment failed. Check student ID and course ID.");
                        } 
                        
                        break;
                    case 5:
                        foreach (var stud in studentManager.Students)
                        {
                            Console.WriteLine(stud.PrintDetails());
                        }
                        break;
                    case 6:
                        foreach (var cour in studentManager.Courses)
                        {
                            Console.WriteLine(cour.PrintDetails());
                        }
                        break;
                    case 7:
                        foreach (var instruc in studentManager.Instructors)
                        {
                            Console.WriteLine(instruc.PrintDetails());
                        }
                        break;
                    case 8:
                        Console.WriteLine("1: To search by name \n2: To search by id");
                        choice = Convert.ToInt32(Console.ReadLine());
                        if(choice == 1)
                        {
                            StudentName = Console.ReadLine();
                            student = studentManager.FindStudent(StudentName);
                            if(student != null)
                            {
                                Console.WriteLine(student.PrintDetails());
                            }
                            else
                            {
                                Console.WriteLine("There is no student with this name");
                            }
                        }
                        else if(choice == 2){
                            StudentId = Convert.ToInt32(Console.ReadLine());
                            student = studentManager.FindStudent(StudentId);
                            if (student != null)
                            {
                                Console.WriteLine(student.PrintDetails());
                            }
                            else
                            {
                                Console.WriteLine("There is no student with this id");
                            }
                        }
                        else {
                            Console.WriteLine("invalid input");
                        }
                            break;
                    case 9:
                        Console.WriteLine("1: To search by name \n2: To search by id");
                        choice = Convert.ToInt32(Console.ReadLine());
                        if (choice == 1)
                        {
                            title = Console.ReadLine();
                            course = studentManager.FindCourse(title);
                            if(course != null)
                            {
                                Console.WriteLine(course.PrintDetails());
                            }
                            else
                            {
                                Console.WriteLine("There is no course with this title");
                            }
                        }
                        else if (choice == 2)
                        {
                            CourseId = Convert.ToInt32(Console.ReadLine());
                            course = studentManager.FindCourse(CourseId);
                            if (course != null)
                            {
                                Console.WriteLine(course.PrintDetails());
                            }
                            else
                            {
                                Console.WriteLine("There is no course with this id");
                            }
                        }
                        else
                        {
                            Console.WriteLine("invalid input");
                        }
                        break;
                    case 10:
                        flag = false;
                        break;
                    case 11:
                        Console.WriteLine("enter student id");
                        StudentId = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("enter course id");
                        CourseId = Convert.ToInt32(Console.ReadLine());
                        student = studentManager.FindStudent(StudentId);
                        course = studentManager.FindCourse(CourseId);
                        if(student != null && course != null)
                        {
                            if (student.IsEnrolled(course))
                            {
                                Console.WriteLine("The student is enrolled in this course");
                            }
                            else
                            {
                                Console.WriteLine("The student is not enrolled in this course");
                            }
                        }
                        else
                        {
                            Console.WriteLine("There is no student or course with this id");
                        }
                        break;
                    case 12:
                        Console.Write("Enter course ID: ");
                        CourseId = Convert.ToInt32(Console.ReadLine());
                        course = studentManager.FindCourse(CourseId);
                        if(course != null)
                        {
                            Console.WriteLine($"The instructor name is: {course.Instructor.Name}");
                        }
                        else
                        {
                            Console.WriteLine("There is no course with this id");
                        }

                        break;
                    default:
                        Console.WriteLine("invalid input");
                        break;
                        
                }
            } while (flag);
        }
    }
}
