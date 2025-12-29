using System.Text.Json;

namespace LibStore;

public class JsonSerializer : ISerializer
{
    private readonly JsonSerializerOptions _options;

    public JsonSerializer(JsonSerializerOptions options)
    {
        _options = options;
    }
    
    public T? Deserialize<T>(string data) where T : class
    {
        return System.Text.Json.JsonSerializer.Deserialize<T>(data, _options);
    }

    public string Serialize<T>(T obj) where T : class
    {
        return System.Text.Json.JsonSerializer.Serialize(obj, _options);
    }
}