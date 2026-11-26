namespace DelegatesAndEvents;

public sealed class FileArgs(string fileName) : EventArgs
{
    public string FileName { get; } = fileName;
    public bool Cancel { get; set; }
}
