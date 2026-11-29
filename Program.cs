using System.Text;
using DelegatesAndEvents;

Console.OutputEncoding = Encoding.UTF8;

Product[] products =
[
    new("Клавиатура", 3500),
    new("Монитор", 18000),
    new("Мышь", 2000)
];

Product mostExpensive = products.GetMax((Product product) => product.Price);
Console.WriteLine($"Максимальный элемент: {mostExpensive.Name}, цена: {mostExpensive.Price}.");

string directoryPath = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
const int fileLimit = 2;
int foundFileCount = 0;

try
{
    Console.WriteLine($"Поиск с отменой после {fileLimit} файлов:");
    SearchFiles(directoryPath, _ => ++foundFileCount >= fileLimit);

    Console.WriteLine("Поиск с отменой при обнаружении .exe:");
    SearchFiles(directoryPath, path =>
        Path.GetExtension(path).Equals(".exe", StringComparison.OrdinalIgnoreCase));
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
{
    Console.Error.WriteLine($"Ошибка поиска: {error.Message}");
    return 1;
}

return 0;

static void SearchFiles(string directoryPath, Func<string, bool> shouldStop)
{
    var searcher = new FileSearcher();
    searcher.FileFound += (sender, fileArgs) => PrintFile(sender, fileArgs, shouldStop);
    Console.WriteLine($"Поиск файлов в каталоге: {directoryPath}");
    searcher.Search(directoryPath);
}

static void PrintFile(object? sender, FileArgs args, Func<string, bool> shouldStop)
{
    Console.WriteLine($"FileFound: {args.FileName}");
    if (shouldStop(args.FileName))
    {
        args.Cancel = true;
        Console.WriteLine("Обработчик отменил дальнейший поиск: выполнено условие остановки.");
    }
}
