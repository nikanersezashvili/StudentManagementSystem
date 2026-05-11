using StudentManagementSystem.Model;
using StudentManagementSystem.Exceptions;
using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Services
{
    public class GradingService : IGradingService
    {
        public void AddGrade(Student student, Course course, double score)
        {
            if (score < 0 || score > 100)
            {
                throw new InvalidGradeException("Score must be 0-100");
            }

            bool found = false;
            foreach (Student s in course.EnrolledStudents)
            {
                if (s.Id == student.Id)
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                throw new InvalidGradeException("Student not in this course");
            }

            Grade grade = new Grade();
            grade.EnrolledCourse = course;
            grade.Score = score;

            student.Grades.Add(grade);
        }
    }
}