using _LabTracker.Services;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Input;

namespace _LabTracker.ViewModel
{
    internal class CodeViewModel : BaseViewModel
    {
        private readonly IWindowService _windowService;

        private string _taskNumber;
        private string _codeText = string.Empty;

        // профиль запуска для dotnet run (проверьте имена в launchSettings.json)
        private record WebProject(string Name, string CsprojPath, string Profile);

        private static readonly WebProject Api = new("API",
            @"D:\Dev\LabTracker\Web1_Laboratornaya.API\Web1_Laboratornaya.API.csproj", "https");
        private static readonly WebProject Ui = new("UI",
            @"D:\Dev\LabTracker\Web1_Laboratornaya\Web1_Laboratornaya.csproj", "https");
        private static readonly WebProject Blazor = new("Blazor",
            @"D:\Dev\LabTracker\Web1_Laboratornaya.Blazor\Web1_Laboratornaya.Blazor.csproj", "https");

        // какие проекты нужны для каждой лабы (ключ - начало taskNumber)
        private static readonly Dictionary<string, WebProject[]> WebLabs = new()
{
    { "Web5", new[] { Ui } },            // лаба 5: UI без API
    { "Web6", new[] { Api, Ui } },
    { "Web7", new[] { Api, Ui } },
    { "Web8", new[] { Api, Ui } },
    { "Web9", new[] { Api, Blazor } },   // или { Api, Ui, Blazor }
};

        public string TaskNumber
        {
            get => _taskNumber;
            set
            {
                if (_taskNumber != value)
                {
                    _taskNumber = value;
                    OnPropertyChanged(nameof(TaskNumber));
                }
            }
        }

        public string CodeText
        {
            get => _codeText;
            set
            {
                if (_codeText != value)
                {
                    _codeText = value;
                    OnPropertyChanged(nameof(CodeText));
                }
            }
        }

        public ICommand RunCommand { get; }

        public CodeViewModel(string taskNumber, IWindowService windowService)
        {
            _windowService = windowService ?? throw new ArgumentNullException(nameof(windowService));
            TaskNumber = taskNumber;
            CodeText = LoadCode(taskNumber);
            RunCommand = new RelayCommand(RunTask);
        }

        private string LoadCode(string taskNumber)
        {
            try
            {
                string projectPath = @"D:\Dev\LabTracker\_LabTracker\Data";

                if (!Directory.Exists(projectPath))
                    return $"// Папка не найдена: {projectPath}";

                // Ищем файл, имя которого точно совпадает с taskNumber
                var txtFile = Directory
                    .GetFiles(projectPath, "*.txt")
                    .FirstOrDefault(f =>
                        Path.GetFileNameWithoutExtension(f)
                            .StartsWith(taskNumber, StringComparison.OrdinalIgnoreCase));

                if (txtFile != null)
                    return File.ReadAllText(txtFile);
                else
                    return $"// Файл для задания {taskNumber} не найден";
            }
            catch (Exception ex)
            {
                return $"// Ошибка загрузки кода: {ex.Message}";
            }
        }

        private async void RunTask(object parameter)
        {
            try
            {
                // Веб-лабы: запуск нескольких проектов через dotnet run
                var web = WebLabs.FirstOrDefault(w =>
                    TaskNumber.StartsWith(w.Key, StringComparison.OrdinalIgnoreCase));
                if (web.Value != null)
                {
                    await StartWebProjectsAsync(web.Value);
                    return;
                }

                // Остальные задания: как было
                string exeFolder = @"D:\Dev\LabTracker";

                var exeFile = Directory
                    .GetFiles(exeFolder, "*.exe", SearchOption.AllDirectories)
                    .FirstOrDefault(f =>
                        Path.GetFileNameWithoutExtension(f)
                            .StartsWith(TaskNumber, StringComparison.OrdinalIgnoreCase));

                if (exeFile != null)
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = exeFile,
                        UseShellExecute = true,
                        CreateNoWindow = false
                    });
                }
                else
                {
                    ShowResult($"Exe для задания {TaskNumber} не найден в {exeFolder}");
                }
            }
            catch (Exception ex)
            {
                ShowResult($"Ошибка выполнения: {ex.Message}");
            }
        }

        private async Task StartWebProjectsAsync(WebProject[] projects)
        {
            // 1. Сначала собираем проекты ПО ОЧЕРЕДИ: общий проект Domain
            //    нельзя собирать параллельно, иначе файлы будут заняты
            foreach (var p in projects)
            {
                var error = await BuildAsync(p.CsprojPath);
                if (error != null)
                {
                    ShowResult($"Не удалось собрать {p.Name}:\n{error}");
                    return;
                }
            }

            // 2. Запускаем каждый проект в своём окне консоли (API первым)
            foreach (var p in projects)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = $"run --project \"{p.CsprojPath}\" --launch-profile {p.Profile} --no-build",
                    WorkingDirectory = Path.GetDirectoryName(p.CsprojPath)!,
                    UseShellExecute = true
                });
                // небольшая пауза, чтобы API успел подняться до UI и Blazor
                await Task.Delay(2500);
            }
        }

        // Возвращает null при успехе или текст ошибки
        private static async Task<string?> BuildAsync(string csprojPath)
        {
            var psi = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = $"build \"{csprojPath}\" -nologo -v q",
                WorkingDirectory = Path.GetDirectoryName(csprojPath)!,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8
            };
            using var process = Process.Start(psi)!;
            var output = await process.StandardOutput.ReadToEndAsync();
            var errors = await process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();
            return process.ExitCode == 0 ? null : (output + errors);
        }

        private void ShowResult(string message)
        {
            _windowService.ShowMessage(message);
        }
    }
}