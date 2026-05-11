using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace StudentManagementSystem.Model
{
    public class Student : Person
    {
        public List<Grade> Grades { get; set; }

        public Student()
        {
            Grades = new List<Grade>();
        }

        public override void PrintDetails()
        {
            Console.WriteLine("Student: " + Name + " (" + Id + ")");
        }
    }
}