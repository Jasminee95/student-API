using student_API.Models;
namespace student_API.Services;

public class StudentService : IStudentService
{
    private readonly List<Student> _students = [];
    private int _nextId = 1;

    public IEnumerable<Student> GetAll() => _students;

    public Student? GetById(int id) => _students.FirstOrDefault(s => s.Id == id);

    public Student? Create(string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        if (age < 0) return null;

        var student = new Student(_nextId++, name, age);
        _students.Add(student);
        return student;
    }
    public bool Delete(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student is null) return false;

        _students.Remove(student);
        return true;
    }
    public Student? Update(int id, string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        if (age < 0) return null;

        var existing = _students.FirstOrDefault(s => s.Id == id);
        if (existing is null) return null;

        var updated = existing with { Name = name, Age = age };

        var index = _students.IndexOf(existing);
        _students[index] = updated;

        return updated;
    }
}