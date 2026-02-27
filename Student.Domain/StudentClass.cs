namespace StudentApp.Domain;

public class Student  
{
    private Student() { } // for EF 
    public int Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Surname { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public GradeBook GradeBook { get; private set; } = null!;
    public Student(int id, string name, string surname, string email)
    {
        Id = id;
        Name = name;
        Surname = surname;
        Email = email;
        GradeBook = new GradeBook();
    }
    //_______exeption__List
    public void UpdateEmail(string newEmail)
    {
        if (string.IsNullOrWhiteSpace(newEmail))
            throw new ArgumentException("Email invalid");

        Email = newEmail;
    }
}
