namespace StudentApp.Domain;

public class GradeBook
{
    internal GradeBook() { } // EF

    private readonly List<Lecture> _lectures = new();

    public IReadOnlyCollection<Lecture> Lectures => _lectures.AsReadOnly();

    public void AddLecture(string name, int credit, int score)
    {
        _lectures.Add(new Lecture(name, credit, score));
    }

    public double CalculateGpa()
    {
        if (!_lectures.Any()) return 0;

        var totalCredits = _lectures.Sum(l => l.Credit);
        var totalScore = _lectures.Sum(l => l.Score);

        return totalScore / totalCredits;
    }
}