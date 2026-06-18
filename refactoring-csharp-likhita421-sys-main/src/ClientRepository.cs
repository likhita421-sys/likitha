using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace com.speechify;

public class ClientRepository
{
    private const string DB_FILE = "db.json";
    private readonly JsonSerializer _jsonSerializer;

    public ClientRepository()
    {
        _jsonSerializer = new JsonSerializer();
    }

    public async Task<Client?> GetById(string id)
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
                var clients = root["clients"] as JArray;

                if (clients == null)
                {
                    return null;
                }

                foreach (var clientToken in clients)
                {
                    var clientNode = clientToken as JObject;
                    if (clientNode?["id"]?.ToString() == id)
                    {
                        var client = new Client
                        {
                            Id = clientNode["id"]?.ToString() ?? string.Empty,
                            Name = clientNode["name"]?.ToString() ?? string.Empty
                        };
                        return client;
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

    public async Task<List<Client>> GetAll()
    {
        return await Task.Run(() =>
        {
            try
            {
                if (!File.Exists(DB_FILE))
                {
                    return new List<Client>();
                }

                var json = File.ReadAllText(DB_FILE);
                var root = JObject.Parse(json);
                var clients = root["clients"] as JArray;
                var clientList = new List<Client>();

                if (clients == null)
                {
                    return clientList;
                }

                foreach (var clientToken in clients)
                {
                    var clientNode = clientToken as JObject;
                    var client = new Client
                    {
                        Id = clientNode?["id"]?.ToString() ?? string.Empty,
                        Name = clientNode?["name"]?.ToString() ?? string.Empty
                    };
                    clientList.Add(client);
                }
                return clientList;
            }
            catch
            {
                return new List<Client>();
            }
        });
    }
}

