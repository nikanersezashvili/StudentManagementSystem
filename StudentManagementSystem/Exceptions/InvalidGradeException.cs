using System;

namespace StudentManagementSystem.Exceptions
{
    public class InvalidGradeException : Exception
    {
        public InvalidGradeException(string message) : base(message) { }
    }
}