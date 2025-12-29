namespace LibStore;

internal class DirectWriteStrategy : IWriteStrategy
{
    public async Task WriteAsync<T>(ISerializer serializer, string path, T data) where T : class, new()
    {
        var serialized = serializer.Serialize(data);
        await File.WriteAllTextAsync(path, serialized);
    }

    public void Write<T>(ISerializer serializer, string path, T data) where T : class, new()
    {
        var serialized = serializer.Serialize(data);
        File.WriteAllText(path, serialized);
    }
}