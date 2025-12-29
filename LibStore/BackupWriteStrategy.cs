namespace LibStore;

internal class BackupWriteStrategy : IWriteStrategy
{
    private int _maxBackups;

    public BackupWriteStrategy(int maxBackups)
    {
        _maxBackups = maxBackups;
    }

    public async Task WriteAsync<T>(ISerializer serializer, string path, T data) where T : class, new()
    {
        CreateBackup(path);

        var tempPath = path + ".tmp";
        var serialized = serializer.Serialize(data);

        await File.WriteAllTextAsync(tempPath, serialized);
        File.Move(tempPath, path, overwrite: true);
    }

    public void Write<T>(ISerializer serializer, string path, T data) where T : class, new()
    {
        CreateBackup(path);

        var tempPath = path + ".tmp";
        var serialized = serializer.Serialize(data);

        File.WriteAllText(tempPath, serialized);
        File.Move(tempPath, path, overwrite: true);
    }
    
    private void CreateBackup(string path)
    {
        if (!File.Exists(path))
        {
            return;
        }

        for (var i = _maxBackups - 1; i > 0; i--)
        {
            var current = GetBackupPath(path, i);
            var next = GetBackupPath(path, i + 1);

            if (File.Exists(current))
            {
                File.Copy(current, next, overwrite: true);
            }
        }

        var backup1 = GetBackupPath(path, 1);
        File.Copy(path, backup1, overwrite: true);
    }
    
    private string GetBackupPath(string path, int index) => $"{path}.bak{index}";
}