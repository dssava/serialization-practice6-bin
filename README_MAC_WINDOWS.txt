Практична робота №6 — універсальний набір

У папці є 2 варіанти проекту:

1. PracticalWork6ConsoleCrossPlatform
   - запускається на macOS, Windows і Linux
   - створює students.bin, students.json, students.xml, appsettings.xml
   - підходить, щоб швидко отримати файл BIN навіть на Mac

2. WindowsWinForms_Reference
   - WinForms-версія для Windows
   - її можна використати для скріну форми, якщо викладачу потрібне саме вікно програми

Запуск кросплатформної версії:

1) Відкрити термінал у папці PracticalWork6ConsoleCrossPlatform
2) Виконати:
   dotnet run
3) У меню натиснути:
   1  -> додати демо-дані
   3  -> зберегти дані
   1  -> BIN
4) Файл students.bin з'явиться у bin/Debug/net8.0/

Корисні команди:
   dotnet restore
   dotnet build
   dotnet run

