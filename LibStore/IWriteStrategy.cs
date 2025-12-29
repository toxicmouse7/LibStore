namespace LibStore;

internal interface IWriteStrategy
{
    Task WriteAsync<T>(ISerializer serializer, string path, T data) where T : class, new();
    void Write<T>(ISerializer serializer, string path, T data) where T : class, new();
}