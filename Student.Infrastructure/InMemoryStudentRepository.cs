namespace StudentApp.Infrastructure;
using  StudentApp.Domain;
public class InMemoryStudentRepository : IStudentRepository
{
    private List<Student> _students = new();

    public void Add(Student student)
    {
        _students.Add(student);
    }

    public List<Student> GetAll()
    {
        return _students;
    }

    public Student? GetById(int id)
    {
        return _students.FirstOrDefault(s => s.Id == id);
    }
}