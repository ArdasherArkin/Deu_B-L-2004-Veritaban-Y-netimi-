namespace StudentApp.Domain;

public class StudentService
{
    private readonly IStudentRepository _repository;

    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
    }

    public void CreateStudent(int id, string name, string surname, string email)
    {
        var student = new Student(id, name, surname, email);
        _repository.Add(student);
    }

    public List<Student> GetAllStudents()
    {
        return _repository.GetAll();
    }
}