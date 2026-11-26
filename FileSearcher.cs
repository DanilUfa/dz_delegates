namespace DelegatesAndEvents;

public sealed class FileSearcher
{
    public event EventHandler<FileArgs>? FileFound;

    public void Search(string directoryPath)
    {
        foreach (string fileName in Directory.EnumerateFiles(directoryPath, "*", SearchOption.AllDirectories))
        {
            var args = new FileArgs(fileName);
            FileFound?.Invoke(this, args);
            if (args.Cancel)
            {
                return;
            }
        }
    }
}
