public class Student : Person
{
    private List<Evaluation> cours;

    public Student(string firstname, string lastname) :
    base(firstname, lastname)
    {
        cours = new List<Evaluation>();
    }

    public void Add(Evaluation evaluation)
    {
        cours.Add(evaluation);
    }

    public double Average()
    {
        int sum = 0;
        int sumECTS = 0;
        for (int i = cours.Count - 1; i > 0; i--)
        {
            sum = sum + cours[i].Note() * cours[i].activity.ECTS;
            sumECTS = sumECTS + cours[i].activity.ECTS;
        }
        return sum / sumECTS;
    }
    
    public string Bulletin()
    {
        string bull = $"Bulletin de {base.Displayname()}\n";
        foreach (Evaluation eval in cours)
        {
            bull += $"{eval.activity}\n";
        }
        bull += $"{Average()}";
        return bull;
    }
}