namespace LibStore;

public static class Store
{
    public static StoreBuilder<TStored> For<TStored>() where TStored : class, new()
    {
        return new StoreBuilder<TStored>();
    }
}

public class Store<TStored> where TStored : class, new()
{
    private readonly StoreSettings _storeSettings;
    private readonly ISerializer _serializer;
    private readonly IReadStrategy _readStrategy;
    private readonly IWriteStrategy _writeStrategy;

    internal Store(StoreSettings storeSettings)
    {
        _storeSettings = storeSettings;
        _readStrategy = _storeSettings.ReadStrategy!;
        _writeStrategy = _storeSettings.WriteStrategy!;
        _serializer = _storeSettings.Serializer!;
    }

    public async Task<TStored> GetAsync()
    {
        try
        {
            var data = await _readStrategy.ReadAsync<StoredData<TStored>>(_serializer, _storeSettings.FilePath);

            if (_storeSettings.Version is null || _storeSettings.Version == data.Version)
            {
                return data.Data;
            }

            if (_storeSettings.DefaultValue is not null)
            {
                return (TStored)_storeSettings.DefaultValue;
            }
                
            throw new Exception($"Version mismatch." +
                                $" Current version: {data.Version}." +
                                $" Desired version: {_storeSettings.Version}");

        }
        catch (FileNotFoundException)
        {
            if (_storeSettings.DefaultValue is not null)
            {
                return (TStored)_storeSettings.DefaultValue;
            }

            throw;
        }
    }

    public TStored Get()
    {
        try
        {
            var data = _readStrategy.Read<StoredData<TStored>>(_serializer, _storeSettings.FilePath);

            if (_storeSettings.Version is null || _storeSettings.Version == data.Version)
            {
                return data.Data;
            }

            if (_storeSettings.DefaultValue is not null)
            {
                return (TStored)_storeSettings.DefaultValue;
            }
                
            throw new Exception($"Version mismatch." +
                                $" Current version: {data.Version}." +
                                $" Desired version: {_storeSettings.Version}");

        }
        catch (FileNotFoundException)
        {
            if (_storeSettings.DefaultValue is not null)
            {
                return (TStored)_storeSettings.DefaultValue;
            }

            throw;
        }
    }
    
    public async Task UpdateAsync(TStored instance)
    {
        var data = new StoredData<TStored>
        {
            Data = instance,
            Version = _storeSettings.Version
        };
        
        await _writeStrategy.WriteAsync(_serializer, _storeSettings.FilePath, data);
    }
    
    public void Update(TStored instance)
    {
        var data = new StoredData<TStored>
        {
            Data = instance,
            Version = _storeSettings.Version
        };
        
        _writeStrategy.Write(_serializer, _storeSettings.FilePath, data);
    }
}