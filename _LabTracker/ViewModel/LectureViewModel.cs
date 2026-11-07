using _LabTracker.Services;
using System.IO;

namespace _LabTracker.ViewModel
{
    public class LectureViewModel : BaseViewModel
    {
        private readonly IWindowService _windowService;
        private string _pdfPath = string.Empty;

        public string LectureNumber { get; }

        public string? PdfPath
        {
            get => _pdfPath;
            private set
            {
                _pdfPath = value;
                OnPropertyChanged(nameof(PdfPath));
            }
        }

        public LectureViewModel(string lectureNumber, IWindowService windowService)
        {
            _windowService = windowService ?? throw new ArgumentNullException(nameof(windowService));
            LectureNumber = lectureNumber;
            LoadLecturePdf();
        }

        public static string FindPdf(string lectureNumber)
        {
            string projectPath = @"D:\Dev\LabTracker\_LabTracker\Data";

            if (!Directory.Exists(projectPath))
                return null;

            return Directory
                .GetFiles(projectPath, "*.pdf")
                .FirstOrDefault(f =>
                    Path.GetFileNameWithoutExtension(f)
                        .StartsWith(lectureNumber, StringComparison.OrdinalIgnoreCase));
        }

        private void LoadLecturePdf()
        {
            var pdfFile = FindPdf(LectureNumber);

            if (pdfFile != null)
                PdfPath = new Uri(pdfFile).AbsoluteUri;
            else
                _windowService.ShowMessage($"PDF для лекции {LectureNumber} не найден");
        }
    }
}