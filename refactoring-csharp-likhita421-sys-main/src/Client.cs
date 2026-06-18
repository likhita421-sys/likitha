namespace com.speechify;

public class Client
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public Client()
    {
    }

    public Client(string id, string name)
    {
        Id = id;
        Name = name;
    }
}

