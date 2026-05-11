using System;
using System.Collections.Generic;

namespace StudentManagementSystem.Model
{
    public class Teacher : Person
    {
        public List<Course> CoursesTaught { get; set; }

        public Teacher()
        {
            CoursesTaught = new List<Course>();
        }

        public override void PrintDetails()
        {
            Console.WriteLine("Teacher: " + Name + " (" + Id + ")");
        }
    }
}