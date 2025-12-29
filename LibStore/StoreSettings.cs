namespace LibStore;

internal class StoreSettings
{
    public string FilePath { get; set; } = null!;
    public ISerializer? Serializer { get; set; }
    public bool PrettyPrint { get; set; } = false;
    public string? Extension { get; set; }
    public object? DefaultValue { get; set; }
    public IReadStrategy? ReadStrategy { get; set; }
    public IWriteStrategy? WriteStrategy { get; set; }
    public string? Version { get; set; }
}