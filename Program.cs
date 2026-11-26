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
var searcher = new FileSearcher();

// Полный обход: сообщение для каждого найденного файла.
searcher.FileFound += PrintFile;
try
{
    Console.WriteLine($"Поиск файлов в каталоге: {directoryPath}");
    searcher.Search(directoryPath);
    searcher.FileFound -= PrintFile;

    // Второй обход показывает отмену из обработчика после первого файла.
    searcher.FileFound += CancelAfterFirstFile;
    Console.WriteLine("Повторный поиск с отменой после первого файла:");
    searcher.Search(directoryPath);
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
{
    Console.Error.WriteLine($"Ошибка поиска: {error.Message}");
    return 1;
}

return 0;

static void PrintFile(object? sender, FileArgs args)
{
    Console.WriteLine($"FileFound: {args.FileName}");
}

static void CancelAfterFirstFile(object? sender, FileArgs args)
{
    Console.WriteLine($"FileFound: {args.FileName}");
    args.Cancel = true;
    Console.WriteLine("Обработчик отменил дальнейший поиск.");
}
