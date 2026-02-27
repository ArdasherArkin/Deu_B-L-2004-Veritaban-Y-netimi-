namespace StudentApp.Domain;

public class Lecture
{
    private Lecture() { } // EF

    public Lecture(string name, int credit, int score)
    {
        Name = name;
        Credit = credit;
        UpdateScore(score);
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = null!;
    public int Credit { get; private set; }
    public int Score { get; private set; }

    public void UpdateScore(int newScore)
    {
        if (newScore < 0 || newScore > 100)
            throw new ArgumentException("Invalid score");

        Score = newScore;
    }
}