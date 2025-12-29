namespace LibStore;

public class BackupReadStrategy : IReadStrategy
{
    private readonly int _maxBackups;

    public BackupReadStrategy(int maxBackups)
    {
        _maxBackups = maxBackups;
    }

    public async Task<T> ReadAsync<T>(ISerializer serializer, string path) where T : class, new()
    {
        if (!File.Exists(path))
        {
            return RestoreFromBackup<T>(serializer, path) ??
                   throw new FileNotFoundException($"File not found: {path}.");
        }

        try
        {
            var serialized = await File.ReadAllTextAsync(path);
            return serializer.Deserialize<T>(serialized) ?? throw new Exception("Unable to deserialize");
        }
        catch (Exception)
        {
            var restored = RestoreFromBackup<T>(serializer, path);
            if (restored is null)
            {
                throw;
            }

            return restored;
        }
    }

    public T Read<T>(ISerializer serializer, string path) where T : class, new()
    {
        if (!File.Exists(path))
        {
            return RestoreFromBackup<T>(serializer, path) ??
                   throw new FileNotFoundException($"File not found: {path}.");
        }

        try
        {
            var serialized = File.ReadAllText(path);
            return serializer.Deserialize<T>(serialized) ?? throw new Exception("Unable to deserialize");
        }
        catch (Exception)
        {
            var restored = RestoreFromBackup<T>(serializer, path);
            if (restored is null)
            {
                throw;
            }

            return restored;
        }
    }

    private T? RestoreFromBackup<T>(ISerializer serializer, string path) where T : class, new()
    {
        for (var i = 1; i <= _maxBackups; i++)
        {
            var backupPath = GetBackupPath(path, i);
            if (!File.Exists(backupPath))
            {
                continue;
            }


            var text = File.ReadAllText(backupPath);
            var serialized = serializer.Deserialize<T>(text);

            File.Copy(backupPath, path, overwrite: true);

            return serialized;
        }

        return null;
    }

    private string GetBackupPath(string path, int index) => $"{path}.bak{index}";
}