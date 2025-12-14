public class Activity
{
    public int ECTS;
    public string Name;
    public string Code;
    public Teacher Teacher;

    public Activity(int ects, string name, string code, Teacher teacher)
    {
        this.ECTS = ects;
        this.Name = name;
        this.Code = code;
        this.Teacher = teacher;
    }
    
    public override string ToString()
    {
        return string.Format("{0}   {1}   {2}   {3}", Code, Name, Teacher, ECTS);
    }
}

