namespace com.speechify;

public class User
{
    public string Id { get; set; } = string.Empty;
    public Client Client { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Firstname { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public bool HasCreditLimit { get; set; }
    public double CreditLimit { get; set; }

    public User()
    {
    }

    public User(string id, Client client, DateTime dateOfBirth, string email,
                string firstname, string surname, bool hasCreditLimit, double creditLimit)
    {
        Id = id;
        Client = client;
        DateOfBirth = dateOfBirth;
        Email = email;
        Firstname = firstname;
        Surname = surname;
        HasCreditLimit = hasCreditLimit;
        CreditLimit = creditLimit;
    }
}

