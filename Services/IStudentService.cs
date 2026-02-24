using student_API.Models;
namespace student_API.Services;

public interface IStudentService
{
    IEnumerable<Student> GetAll();
    Student? GetById(int id);
    Student? Create(string name, int age);
    Student? Update(int id, string name, int age);
    bool Delete(int id);

}