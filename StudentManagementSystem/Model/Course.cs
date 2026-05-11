using System;
using System.Collections.Generic;
using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Model
{
    public class Course : IPrintable
    {
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public Teacher Instructor { get; set; }
        public List<Student> EnrolledStudents { get; set; }

        public Course()
        {
            EnrolledStudents = new List<Student>();
        }

        public void PrintDetails()
        {
            Console.WriteLine("Course: " + CourseName + " | Instructor: " + Instructor.Name);
        }
    }
}