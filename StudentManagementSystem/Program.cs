using System;
using StudentManagementSystem.Model;
using StudentManagementSystem.Services;
using StudentManagementSystem.Exceptions;

namespace StudentManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            StudentService ss = new StudentService();
            CourseService cs = new CourseService();
            GradingService gs = new GradingService();

            Teacher t1 = new Teacher();
            t1.Id = "T01";
            t1.Name = "Nika Nersezashvili";

            Student s1 = new Student();
            s1.Id = "S01";
            s1.Name = "Ilia Topuria";

            ss.AddStudent(s1);

            Course c1 = new Course();
            c1.CourseId = "C01";
            c1.CourseName = "Programming 101";
            c1.Instructor = t1;

            cs.AddCourse(c1);
            cs.EnrollStudent(c1, s1);

            try
            {
                gs.AddGrade(s1, c1, 85.5);
                gs.AddGrade(s1, c1, 90.0);

                Console.WriteLine("--- System Info ---");
                t1.PrintDetails();
                c1.PrintDetails();
                s1.PrintDetails();

                double avg = ss.CalculateAverageGrade(s1);
                Console.WriteLine("Average Grade: " + avg);

                Console.WriteLine("\n--- Testing Errors ---");
                gs.AddGrade(s1, c1, 101);
            }
            catch (InvalidGradeException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (StudentNotFoundException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (CourseNotFoundException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.ReadLine();
        }
    }
}