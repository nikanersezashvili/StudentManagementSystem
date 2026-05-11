using System.Collections.Generic;
using StudentManagementSystem.Model;
using StudentManagementSystem.Exceptions;

namespace StudentManagementSystem.Services
{
    public class StudentService
    {
        private List<Student> students = new List<Student>();

        public void AddStudent(Student student)
        {
            students.Add(student);
        }

        public Student GetStudent(string id)
        {
            foreach (Student s in students)
            {
                if (s.Id == id)
                {
                    return s;
                }
            }
            throw new StudentNotFoundException("Cannot find student id " + id);
        }

        public double CalculateAverageGrade(Student student)
        {
            if (student.Grades.Count == 0)
            {
                return 0;
            }

            double total = 0;
            foreach (Grade g in student.Grades)
            {
                total += g.Score;
            }
            return total / student.Grades.Count;
        }
    }
}