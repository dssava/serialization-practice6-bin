using PracticalWork6ConsoleCrossPlatform.Models;
using PracticalWork6ConsoleCrossPlatform.Serialization;

namespace PracticalWork6ConsoleCrossPlatform;

internal static class Program
{
    private static readonly string BaseDirectory = AppContext.BaseDirectory;
    private static readonly string BinPath = Path.Combine(BaseDirectory, "students.bin");
    private static readonly string JsonPath = Path.Combine(BaseDirectory, "students.json");
    private static readonly string XmlPath = Path.Combine(BaseDirectory, "students.xml");
    private static readonly string SettingsPath = Path.Combine(BaseDirectory, "appsettings.xml");

    private static StudentRepository _repository = new();
    private static AppSettings _settings = new();

    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        LoadSettings();
        LoadOnStart();
        RunMenu();
    }

    private static void RunMenu()
    {
        while (true)
        {
            Console.Clear();
            PrintHeader();
            PrintStudents();

            Console.WriteLine();
            Console.WriteLine("1 - Додати демо-дані");
            Console.WriteLine("2 - Додати студента вручну");
            Console.WriteLine("3 - Зберегти дані");
            Console.WriteLine("4 - Завантажити дані");
            Console.WriteLine("5 - Налаштування");
            Console.WriteLine("6 - Показати файли результату");
            Console.WriteLine("0 - Вихід");
            Console.Write("Оберіть дію: ");

            switch (Console.ReadLine())
            {
                case "1":
                    FillDemoData();
                    AutoSaveIfNeeded();
                    Pause("Демо-дані додано.");
                    break;
                case "2":
                    AddStudentFromConsole();
                    AutoSaveIfNeeded();
                    break;
                case "3":
                    SaveByFormat(AskFormat("Оберіть формат для збереження"));
                    Pause("Файл збережено.");
                    break;
                case "4":
                    LoadByFormat(AskFormat("Оберіть формат для завантаження"));
                    Pause("Файл завантажено.");
                    break;
                case "5":
                    ConfigureSettings();
                    break;
                case "6":
                    ShowGeneratedFiles();
                    break;
                case "0":
                    return;
                default:
                    Pause("Невідома команда.");
                    break;
            }
        }
    }

    private static void PrintHeader()
    {
        Console.WriteLine("Практична робота №6. Серіалізація та десеріалізація у форматі BIN");
        Console.WriteLine("Кросплатформна версія для macOS / Windows / Linux");
        Console.WriteLine(new string('-', 70));
        Console.WriteLine($"Автозбереження: {(_settings.AutoSaveEnabled ? "увімкнено" : "вимкнено")}");
        Console.WriteLine($"Формат автозбереження: {_settings.AutoSaveFormat}");
        Console.WriteLine($"Формат завантаження при старті: {_settings.LoadFormatOnStart}");
        Console.WriteLine(new string('-', 70));
    }

    private static void PrintStudents()
    {
        if (_repository.Students.Count == 0)
        {
            Console.WriteLine("Список студентів порожній.");
            return;
        }

        Console.WriteLine("Поточні студенти:");
        for (int i = 0; i < _repository.Students.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_repository.Students[i]}");
        }
    }

    private static void FillDemoData()
    {
        _repository.Students.Clear();
        _repository.Students.Add(new Student("Іван Петренко", 19, "CS-21", 90.5));
        _repository.Students.Add(new Student("Марія Коваленко", 20, "CS-21", 95.2));
        _repository.Students.Add(new Student("Олексій Шевченко", 18, "CS-22", 87.4));
    }

    private static void AddStudentFromConsole()
    {
        Console.Write("ПІБ: ");
        string fullName = Console.ReadLine() ?? string.Empty;

        Console.Write("Вік: ");
        int age = int.TryParse(Console.ReadLine(), out int parsedAge) ? parsedAge : 18;

        Console.Write("Група: ");
        string groupName = Console.ReadLine() ?? string.Empty;

        Console.Write("Середній бал: ");
        double score = double.TryParse(Console.ReadLine(), out double parsedScore) ? parsedScore : 0;

        _repository.Students.Add(new Student(fullName, age, groupName, score));
        Pause("Студента додано.");
    }

    private static SerializationFormat AskFormat(string title)
    {
        Console.WriteLine();
        Console.WriteLine(title);
        Console.WriteLine("1 - BIN");
        Console.WriteLine("2 - JSON");
        Console.WriteLine("3 - XML");
        Console.Write("Ваш вибір: ");

        return Console.ReadLine() switch
        {
            "1" => SerializationFormat.Bin,
            "2" => SerializationFormat.Json,
            "3" => SerializationFormat.Xml,
            _ => SerializationFormat.Bin
        };
    }

    private static void SaveByFormat(SerializationFormat format)
    {
        IDataSerializer<StudentRepository> serializer = SerializerFactory.CreateRepositorySerializer(format);
        serializer.Serialize(_repository, GetPathByFormat(format));
    }

    private static void LoadByFormat(SerializationFormat format)
    {
        string path = GetPathByFormat(format);
        if (!File.Exists(path))
        {
            Pause($"Файл не знайдено: {path}");
            return;
        }

        IDataSerializer<StudentRepository> serializer = SerializerFactory.CreateRepositorySerializer(format);
        _repository = serializer.Deserialize(path);
    }

    private static string GetPathByFormat(SerializationFormat format) => format switch
    {
        SerializationFormat.Bin => BinPath,
        SerializationFormat.Json => JsonPath,
        SerializationFormat.Xml => XmlPath,
        _ => BinPath
    };

    private static void ConfigureSettings()
    {
        Console.Clear();
        Console.WriteLine("Налаштування програми");
        Console.WriteLine(new string('-', 40));

        Console.Write($"Автозбереження увімкнено? (y/n, зараз {(_settings.AutoSaveEnabled ? "y" : "n")}): ");
        string? autoSave = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(autoSave))
        {
            _settings.AutoSaveEnabled = autoSave.Trim().Equals("y", StringComparison.OrdinalIgnoreCase);
        }

        _settings.AutoSaveFormat = AskFormat("Оберіть формат автозбереження");
        _settings.LoadFormatOnStart = AskFormat("Оберіть формат завантаження при старті");

        SaveSettings();
        Pause("Налаштування збережено.");
    }

    private static void AutoSaveIfNeeded()
    {
        if (!_settings.AutoSaveEnabled)
        {
            return;
        }

        SaveByFormat(_settings.AutoSaveFormat);
    }

    private static void LoadOnStart()
    {
        string path = GetPathByFormat(_settings.LoadFormatOnStart);
        if (!File.Exists(path))
        {
            return;
        }

        try
        {
            LoadByFormat(_settings.LoadFormatOnStart);
        }
        catch
        {
            // keep empty repository if first-run file is invalid/missing
        }
    }

    private static void LoadSettings()
    {
        _settings = SettingsManager.Load(SettingsPath);
    }

    private static void SaveSettings()
    {
        SettingsManager.Save(SettingsPath, _settings);
    }

    private static void ShowGeneratedFiles()
    {
        Console.Clear();
        Console.WriteLine("Файли результату");
        Console.WriteLine(new string('-', 40));

        PrintFileInfo(BinPath);
        PrintFileInfo(JsonPath);
        PrintFileInfo(XmlPath);
        PrintFileInfo(SettingsPath);

        Pause();
    }

    private static void PrintFileInfo(string path)
    {
        if (File.Exists(path))
        {
            FileInfo info = new(path);
            Console.WriteLine($"{info.Name} | {info.Length} bytes | {info.FullName}");
        }
        else
        {
            Console.WriteLine($"{Path.GetFileName(path)} | ще не створено");
        }
    }

    private static void Pause(string? message = null)
    {
        if (!string.IsNullOrWhiteSpace(message))
        {
            Console.WriteLine();
            Console.WriteLine(message);
        }

        Console.WriteLine("Натисніть Enter...");
        Console.ReadLine();
    }
}
