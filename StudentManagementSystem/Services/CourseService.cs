using System.Collections.Generic;
using StudentManagementSystem.Model;
using StudentManagementSystem.Exceptions;

namespace StudentManagementSystem.Services
{
    public class CourseService
    {
        private List<Course> courses = new List<Course>();

        public void AddCourse(Course course)
        {
            courses.Add(course);
            course.Instructor.CoursesTaught.Add(course);
        }

        public Course GetCourse(string id)
        {
            foreach (Course c in courses)
            {
                if (c.CourseId == id)
                {
                    return c;
                }
            }
            throw new CourseNotFoundException("Cannot find course id " + id);
        }

        public void EnrollStudent(Course course, Student student)
        {
            course.EnrolledStudents.Add(student);
        }
    }
}