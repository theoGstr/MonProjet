public class Person
{
    public string firstname;
    public string lastname;

    public Person(string firstname, string lastname)
    {
        this.firstname = firstname;
        this.lastname = lastname;
    }
    public string Displayname()
    {
        return string.Format("{0} {1}", firstname, lastname);
    }
}