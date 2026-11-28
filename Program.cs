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

// Обработчик выводит первый найденный файл и отменяет дальнейший поиск.
searcher.FileFound += PrintFile;
try
{
    Console.WriteLine($"Поиск файлов в каталоге: {directoryPath}");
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
    args.Cancel = true;
    Console.WriteLine("Обработчик отменил дальнейший поиск.");
}
