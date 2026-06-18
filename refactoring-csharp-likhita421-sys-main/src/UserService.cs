using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace com.speechify;

public class UserService
{
    private const string DB_FILE = "db.json";
    private readonly JsonSerializer _jsonSerializer;
    private ClientRepository? _clientRepository;

    public UserService()
    {
        _jsonSerializer = new JsonSerializer();
    }

    public async Task<bool> AddUser(
        string firstname,
        string surname,
        string email,
        DateTime dateOfBirth,
        string clientId)
    {
        return await Task.Run(async () =>
        {
            try
            {
                if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(surname) || string.IsNullOrEmpty(email))
                {
                    return false;
                }

                if (!File.Exists(DB_FILE))
                {
                    return false;
                }

                var json = File.ReadAllText(DB_FILE);
                var root = JObject.Parse(json);
                var users = root["users"] as JArray;

                if (users == null)
                {
                    return false;
                }

                // Check if user with email already exists
                foreach (var userToken in users)
                {
                    var userNode = userToken as JObject;
                    if (userNode?["email"]?.ToString() == email)
                    {
                        return false;
                    }
                }

                // Check age
                var age = DateTime.Now.Year - dateOfBirth.Year;
                if (DateTime.Now.Month < dateOfBirth.Month ||
                    (DateTime.Now.Month == dateOfBirth.Month && DateTime.Now.Day < dateOfBirth.Day))
                {
                    age--;
                }

                if (age < 21)
                {
                    return false;
                }

                // Get client
                _clientRepository = new ClientRepository();
                var client = await _clientRepository.GetById(clientId);
                if (client == null)
                {
                    Console.Error.WriteLine("Client not found");
                    return false;
                }

                // Create user
                var user = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    Client = client,
                    DateOfBirth = dateOfBirth,
                    Email = email,
                    Firstname = firstname,
                    Surname = surname
                };

                // Set credit limit based on client
                if (client.Name == "VeryImportantClient")
                {
                    user.HasCreditLimit = false;
                }
                else if (client.Name == "ImportantClient")
                {
                    user.HasCreditLimit = true;
                    user.CreditLimit = 10000 * 2;
                }
                else
                {
                    user.HasCreditLimit = true;
                    user.CreditLimit = 10000;
                }

                // Add user to database
                var userJson = JObject.FromObject(user, _jsonSerializer);
                users.Add(userJson);
                File.WriteAllText(DB_FILE, root.ToString(Formatting.Indented));
                return true;
            }
            catch
            {
                return false;
            }
        });
    }

    public async Task<bool> UpdateUser(User user)
    {
        return await Task.Run(() =>
        {
            try
            {
                if (user == null)
                {
                    return false;
                }

                if (!File.Exists(DB_FILE))
                {
                    return false;
                }

                var json = File.ReadAllText(DB_FILE);
                var root = JObject.Parse(json);
                var users = root["users"] as JArray;

                if (users == null)
                {
                    return false;
                }

                // Find and update user
                for (int i = 0; i < users.Count; i++)
                {
                    var userNode = users[i] as JObject;
                    if (userNode?["id"]?.ToString() == user.Id)
                    {
                        var updatedUserJson = JObject.FromObject(user, _jsonSerializer);
                        users[i] = updatedUserJson;
                        File.WriteAllText(DB_FILE, root.ToString(Formatting.Indented));
                        return true;
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        });
    }

    public async Task<List<User>> GetAllUsers()
    {
        return await Task.Run(() =>
        {
            try
            {
                if (!File.Exists(DB_FILE))
                {
                    return new List<User>();
                }

                var json = File.ReadAllText(DB_FILE);
                var root = JObject.Parse(json);
                var users = root["users"] as JArray;
                var userList = new List<User>();

                if (users == null)
                {
                    return userList;
                }

                foreach (var userToken in users)
                {
                    var user = userToken.ToObject<User>(_jsonSerializer);
                    if (user != null)
                    {
                        userList.Add(user);
                    }
                }
                return userList;
            }
            catch
            {
                return new List<User>();
            }
        });
    }

    public async Task<User?> GetUserByEmail(string email)
    {
        return await Task.Run(() =>
        {
            try
            {
                if (!File.Exists(DB_FILE))
                {
                    return null;
                }

                var json = File.ReadAllText(DB_FILE);
                var root = JObject.Parse(json);
                var users = root["users"] as JArray;

                if (users == null)
                {
                    return null;
                }

                foreach (var userToken in users)
                {
                    var userNode = userToken as JObject;
                    if (userNode?["email"]?.ToString() == email)
                    {
                        return userNode.ToObject<User>(_jsonSerializer);
                    }
                }
                return null;
            }
            catch
            {
                return null;
            }
        });
    }
}

