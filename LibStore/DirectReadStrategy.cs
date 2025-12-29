namespace LibStore;

public class DirectReadStrategy : IReadStrategy
{
    public async Task<T> ReadAsync<T>(ISerializer serializer, string path) where T : class, new()
    {
        if (File.Exists(path))
        {
            var text = await File.ReadAllTextAsync(path);

            return serializer.Deserialize<T>(text) ?? throw new Exception("Unable to deserialize");
        }

        throw new FileNotFoundException("File not found", path);
    }

    public T Read<T>(ISerializer serializer, string path) where T : class, new()
    {
        if (File.Exists(path))
        {
            var text = File.ReadAllText(path);

            return serializer.Deserialize<T>(text) ?? throw new Exception("Unable to deserialize");
        }

        throw new FileNotFoundException("File not found", path);
    }
}