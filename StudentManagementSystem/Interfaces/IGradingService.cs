using StudentManagementSystem.Model;

namespace StudentManagementSystem.Interfaces
{
    public interface IGradingService
    {
        void AddGrade(Student student, Course course, double score);
    }
}