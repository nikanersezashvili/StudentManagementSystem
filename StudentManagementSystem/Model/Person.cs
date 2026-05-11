using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Model
{
    public abstract class Person : IPrintable
    {
        public string Id { get; set; }
        public string Name { get; set; }

        public abstract void PrintDetails();
    }
}