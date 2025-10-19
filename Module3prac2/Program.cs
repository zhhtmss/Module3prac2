public class Person
{
    private string fullName_;
    private int age_;

    public Person(string fullName, int age)
    {
        SetFullName(fullName);
        SetAge(age);
    }

    public string GetFullName() { return this.fullName_; }
    public int GetAge() { return this.age_; }

    public void SetFullName(string fullName)
    {
        if (string.IsNullOrEmpty(fullName))
        {
            throw new Exception("Full name cannot be empty.");
        }
        this.fullName_ = fullName;
    }

    public void SetAge(int age) 
    { 
        if (age < 0)
        {
            throw new ArgumentOutOfRangeException("Age cannot be negative.");
        } else if (age > 150)
        {
            throw new Exception("Age seems unrealistic.");
        }
        this.age_ = age;
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Person p1 = new Person("Alice Johnson", 30);
            Console.WriteLine($"Name: {p1.GetFullName()}, Age: {p1.GetAge()}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating person: {ex.Message}");
        }
        Console.WriteLine("Exception 1:");
        try
        {
            Person p2 = new Person("", -5);
            Console.WriteLine($"Name: {p2.GetFullName()}, Age: {p2.GetAge()}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating person: {ex.Message}");
        }
        Console.WriteLine("Exception 2:");
        try
        {
            Person p3 = new Person("Bob Smith", 200);
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Error creating person: {ex.Message}");
        }
    }
}