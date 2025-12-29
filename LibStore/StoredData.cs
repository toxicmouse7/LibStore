namespace LibStore;

public class StoredData<TStored> where TStored : class, new()
{
    public string? Version { get; init; }
    public TStored Data { get; init; } = null!;
}