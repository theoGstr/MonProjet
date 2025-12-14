public class Appreciation : Evaluation
{
    private string appreciation;
    public Appreciation(Activity activity) : this("", activity) { }
    public Appreciation(string appreciation, Activity activity) : base(activity)
    {
        this.appreciation = appreciation;
    }
    public override int Note()
    {
        if (appreciation == "X")
        {
            return 20;
        }
        else if (appreciation == "TB")
        {
            return 16;
        }
        else if (appreciation == "B")
        {
            return 12;
        }
        else if (appreciation == "C")
        {
            return 8;
        }
        else if (appreciation == "N")
        {
            return 4;
        }
        else
        {
            return 0;
        }
    }
    public void SetAppreciation(string appreciation)
    {
        this.appreciation = appreciation;
    }
}