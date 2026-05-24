using Microsoft.Win32;
using FP3PrintingDataWPF.Models;
using FP3PrintingDataWPF.Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace FP3PrintingDataWPF.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private ObservableCollection<Sale> _sales;
        private readonly StatisticsService _statisticsService;
        private readonly ExcelService _excelService;
        private string _lastGeneratedPdfPath;
        private string _currentExcelFile;
        private readonly PdfService _pdfService;
        private readonly TxtService _txtService;

        public MainViewModel()
        {
            _excelService = new ExcelService();
            _statisticsService = new StatisticsService();
            Sales = new ObservableCollection<Sale>();
            _pdfService = new PdfService();
            _txtService = new TxtService();

            OpenExcelCommand = new RelayCommand(OpenExcelFile);
            ClearCommand = new RelayCommand(ClearSales, () => Sales.Any());
            ExitCommand = new RelayCommand(ExitApplication);
            SavePdfReportCommand = new RelayCommand(SaveReport, () => Sales.Any());
            SaveTxtReportCommand = new RelayCommand(SaveTxtReport, () => Sales.Any());
        }

        public ObservableCollection<Sale> Sales
        {
            get => _sales;
            set => SetProperty(ref _sales, value);
        }

        public ICommand OpenExcelCommand { get; }
        public ICommand SavePdfReportCommand { get; }
        public ICommand SaveTxtReportCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand ExitCommand { get; }


        public void OpenExcelFile()
        {
            var dlg = new OpenFileDialog { Filter = "Excel files|*.xlsx;*.xls" }; // создаём диалоговое окно
            if (dlg.ShowDialog() != true) return; // метод сразу завершает работу

            try
            {
                _currentExcelFile = dlg.FileName; // путь к выбранному файлу
                var list = _excelService.OpenExcel(_currentExcelFile, "A:G"); // открываем файл
                foreach (var currentProd in list) Sales.Add(currentProd); // все прочитанные товары из Excel в коллекцию Products
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void SaveReport()
        {
            if (!Sales.Any()) return; // если данных нет, выходим

            try
            {
                var stats = _statisticsService.CalculateStatistics(Sales);

                var dlg = new SaveFileDialog
                {
                    Filter = "PDF files|*.pdf",
                    FileName = "report.pdf",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                };

                if (dlg.ShowDialog() != true) return; // пользователь отменил сохранение

                var pdfPath = dlg.FileName;
                _pdfService.ExportPdf(pdfPath, Sales, stats); // создаём PDF

                _lastGeneratedPdfPath = pdfPath; // сохраняем путь к последнему отчёту
                                                 // открыть окно просмотра
                var pdfViewer = new View.PdfViewerWindow(_lastGeneratedPdfPath);
                pdfViewer.ShowDialog();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
        private void SaveTxtReport()
        {
            if (!Sales.Any()) return;

            try
            {
                var stats = _statisticsService.CalculateStatistics(Sales);

                var dlg = new SaveFileDialog
                {
                    Filter = "Text files|*.txt",
                    FileName = "report.txt",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                };

                if (dlg.ShowDialog() != true) return;

                var txtPath = dlg.FileName;
                _txtService.ExportTxt(dlg.FileName, Sales, stats);
                _lastGeneratedPdfPath = txtPath; // путь к последнему отчету, теперь может быть PDF или TXT

                // открыть окно просмотра
                var viewer = new View.PdfViewerWindow(_lastGeneratedPdfPath);
                viewer.ShowDialog();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void ClearSales()
        {
            Sales.Clear();
        }
        private void ExitApplication()
        {
            Application.Current.Shutdown();
        }
    }
}
