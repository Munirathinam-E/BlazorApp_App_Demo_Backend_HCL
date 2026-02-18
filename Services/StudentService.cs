using BlazorApp1.Models;
namespace BlazorApp1.Services
{
    public class StudentService
    {
        private List<Student> students = new List<Student>();
        public List<Student> GetStudents()
        {
            return students;
        }
        public void AddStudent(Student student)
        {
            student.Id = students.Count + 1; 
            students.Add(student);
            Console.WriteLine("Student Added "+student.Course);
        }
    }
}
