using System;

namespace StudentManagementSystem.Exceptions
{
    public class CourseNotFoundException : Exception
    {
        public CourseNotFoundException(string message) : base(message) { }
    }
}