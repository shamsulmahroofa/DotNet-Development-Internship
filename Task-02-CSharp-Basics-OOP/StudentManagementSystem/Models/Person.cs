namespace StudentManagementSystem.Models;

public abstract class Person
{
    public string Name { get; private set; }
    public string Email { get; private set; }

    protected Person(string name, string email)
    {
        Name = name;
        Email = email;
    }

    public virtual string GetDetails()
    {
        return $"Name: {Name}\nEmail: {Email}";
    }
}