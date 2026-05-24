# _LabTracker

Приложение для отслеживания лабораторных работ и лекций по C#.  
Позволяет открывать задания, просматривать лекции в формате PDF, запускать лабораторные программы и вести учебную деятельность в одном интерфейсе.

## Функции
- Просмотр списка лабораторных работ и лекций.
- Открытие кода заданий из папки `Model`.
- Запуск лабораторных программ через кнопку "Запустить".
- Просмотр лекций в формате PDF через WebView2.

## Зависимости
- .NET 8.0 или выше
- WPF
- Microsoft.Web.WebView2 (v1.0.3800.47)
- DocX (v5.0.0)
- Windows OS

## Структура проекта

_LabTracker/
│
├─ Model/ # txt-коды заданий и PDF лекции
├─ View/ # XAML окна (CodeWindow, LectureWindow, MainWindow)
├─ ViewModel/ # ViewModel для окон
├─ Services/ # Сервисы (WindowService)
├─ _LabTracker.sln # Решение
├─ _LabTracker.csproj # Проект .NET 8 WPF
└─ README.md


## Сборка и запуск
1. Клонируйте репозиторий:
   ```bash
   git clone https://github.com/dnkrshvch/_LabTracker.git
   ```
2. Откройте _LabTracker.sln в Visual Studio 2022 или выше.

3. Восстановите NuGet-пакеты (Microsoft.Web.WebView2 и DocX).

4. Постройте решение (Build Solution).

5. Запустите проект через интерфейс, выбрав нужное задание или лекцию.

## Пути к EXE для лабораторных работ
| Задание | Путь к EXE |
|---------|------------|
| #1      | C:\Dev\_LabTracker\C-SharpLab1\bin\Debug\C-SharpLab1.exe |
| #2      | C:\Dev\_LabTracker\C-SharpLab2\bin\Debug\C-SharpLab2.exe |
| #3      | C:\Dev\_LabTracker\C-SharpLab3\bin\Debug\C-SharpLab3.exe |
| #21     | C:\Dev\_LabTracker\SerializationData\bin\Debug\net8.0-windows\SerializationData.exe |
| #22     | C:\Dev\_LabTracker\ImportingExportingData\bin\Debug\net8.0-windows\ImportingExportingData.exe |
| #23     | C:\Dev\_LabTracker\PrintingData\bin\Debug\net8.0-windows\PrintingData.exe |
| #24     | C:\Dev\_LabTracker\Logging\bin\Debug\net8.0-windows\Logging.exe |
| #25     | C:\Dev\_LabTracker\InternationalConverter\bin\Debug\net8.0-windows\InternationalConverter.exe |
| #26     | C:\Dev\_LabTracker\RegularExpressionsAndValidation\bin\Debug\net8.0-windows\RegularExpressionsAndValidation.exe |

На GitHub ссылки на локальные EXE не будут кликабельны, но в локальной документации они помогут быстро открыть путь в Проводнике.

Лицензия
Проект распространяется под лицензией [MIT](LICENSE).