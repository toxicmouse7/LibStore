namespace LibStore;

public interface IReadStrategy
{
    Task<T> ReadAsync<T>(ISerializer serializer, string path) where T : class, new();
    T Read<T>(ISerializer serializer, string path) where T : class, new();
}