public abstract class Evaluation
{
    public Activity activity;

    public Evaluation(Activity activity)
    {
        this.activity = activity;
    }
    public abstract int Note();
}