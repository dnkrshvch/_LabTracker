using _LabTracker.Services;
using System.Diagnostics;
using System.IO;
using System.Windows.Input;

namespace _LabTracker.ViewModel
{
    internal class CodeViewModel : BaseViewModel
    {
        private readonly IWindowService _windowService;

        private string _taskNumber;
        private string _codeText = string.Empty;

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

        private void RunTask(object parameter)
        {
            try
            {
                string exeFolder = @"D:\Dev\LabTracker";

                // Ищем exe, имя которого точно совпадает с taskNumber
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

        private void ShowResult(string message)
        {
            _windowService.ShowMessage(message);
        }
    }
}