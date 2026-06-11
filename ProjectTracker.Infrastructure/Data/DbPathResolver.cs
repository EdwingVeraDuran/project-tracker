namespace ProjectTracker.Infrastructure.Data;

public static class DbPathResolver
{
    public static string GetDefaultPath()
    {
        var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appFolder = Path.Combine(folder, "ProjectTracker");
        Directory.CreateDirectory(appFolder);
        return Path.Combine(appFolder, "ProjectTracker.db");
    }
}
