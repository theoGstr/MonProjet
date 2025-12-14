public class Cote : Evaluation
{
    private int note;

    public Cote(Activity activity) : base(activity) { }
    public Cote(int note, Activity activity) : base(activity)
    {
        this.note = note;
    }
    public override int Note()
    {
        return note;
    }
    public void SetNote(int note)
    {
        this.note = note;
    }
}    