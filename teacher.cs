public class Teacher : Person
{
    public int salary;

    public Teacher(string firstname, string lastname, int salary) :
    base(firstname, lastname)
    {
        this.salary = salary;
    }
    public override string ToString()
    {
        return base.Displayname();
    }
}