using System.Text.Json;

namespace LibStore;

public class StoreBuilder<TStored> where TStored : class, new()
{
    private readonly StoreSettings _storeSettings = new();

    public StoreBuilder<TStored> WithPath(string path)
    {
        _storeSettings.FilePath = path;
        return this;
    }

    public StoreBuilder<TStored> UseJson(JsonSerializerOptions options)
    {
        _storeSettings.Serializer = new JsonSerializer(options);
        _storeSettings.Extension = "json";
        return this;
    }

    public StoreBuilder<TStored> WithBackups(int maxBackups = 3)
    {
        _storeSettings.ReadStrategy = new BackupReadStrategy(maxBackups);
        _storeSettings.WriteStrategy = new BackupWriteStrategy(maxBackups);
        return this;
    }

    public StoreBuilder<TStored> WithVersioning(string version)
    {
        _storeSettings.Version = version;
        return this;
    }
    
    public Store<TStored> Create()
    {
        if (_storeSettings.Serializer is null)
        {
            UseJson(new JsonSerializerOptions());
        }
        
        if (string.IsNullOrWhiteSpace(_storeSettings.FilePath))
        {
            _storeSettings.FilePath = GenerateDefaultPath<TStored>();
        }

        _storeSettings.ReadStrategy ??= new DirectReadStrategy();
        _storeSettings.WriteStrategy ??= new DirectWriteStrategy();
        
        return new Store<TStored>(_storeSettings);
    }
    
    private string GenerateDefaultPath<T>()
    {
        var fileName = $"{typeof(T).Name.ToLower()}.{_storeSettings.Extension}";

        return fileName;
    }

    public StoreBuilder<TStored> WithDefaultValue(TStored defaultValue)
    {
        _storeSettings.DefaultValue = defaultValue;
        return this;
    }
}