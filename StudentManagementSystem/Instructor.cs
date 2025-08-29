using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    internal class Instructor
    {
        static int cnt = 0;
        public Instructor(string name = "Unknown Instructor", string specialization = null)
        {
            InstructorId = cnt++;
            Name = name;
            Specialization = specialization;
        }
        public int InstructorId { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }
        public string PrintDetails()
        {
            return $"Instructor id: {InstructorId}, Name: {Name}, Specialization: {Specialization}";
        }
    }
}
