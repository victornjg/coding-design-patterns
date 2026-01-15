using System.Text.RegularExpressions;

//var u1 = new User("John", "john_invalid.mail.com");
var u1 = new User("John", "john_valid@mail.com");

//var c1 = new Company("John's Burger House", "john_burger_house_invalid.mail.com");
var c1 = new Company("John's Burger House", "john_burger_house_valid@mail.com");

Console.WriteLine($"Hello {u1.Name}!");
Console.WriteLine($"Let's start making business with {c1.Name}, in the following e-mail address {c1.Email}");

public class User
{
    public string Name { get; }

    public string Email 
    {
        get
        {
            return _email.Value;
        }
    }

    private readonly Email _email;
    

    public User(string name, string email)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentNullException(nameof(name));

        Name = name;
        _email = new Email(email);
    }
}

public class Company
{
    public string Name { get; }

    public string Email 
    {
        get
        {
            return _email.Value;
        }
    }

    private readonly Email _email;
    

    public Company(string name, string email)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentNullException(nameof(name));

        Name = name;
        _email = new Email(email);
    }
}

public class Email
{
    public string Value { get; }

    public Email(string email)
    {
        if (string.IsNullOrEmpty(email))
            throw new ArgumentNullException(nameof(email));

        if (!Regex.IsMatch(email, @"^((?!\.)[\w\-_.]*[^.])(@\w+)(\.\w+(\.\w+)?[^.\W])$"))
            throw new ArgumentException("Invalid e-mail address");

        Value = email;
    }
}