using FP2ImportingExportingDataWPF.Models;
using FP2ImportingExportingDataWPF.Services;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace FP2ImportingExportingDataWPF.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly AggregateService _importService = new AggregateService();
        private readonly ExcelService _excelService;
        private readonly WordService _wordService;

        private ObservableCollection<Product> _products;
        private string _statusMessage;
        private string _currentExcelFile;

        public MainViewModel()
        {
            _excelService = new ExcelService();
            _wordService = new WordService();
            Products = new ObservableCollection<Product>();

            OpenExcelCommand = new RelayCommand(OpenExcelFile);
            SaveExcelCommand = new RelayCommand(SaveToExcel, () => Products.Any());
            CreateExcelReportCommand = new RelayCommand(CreateExcelReport, () => Products.Any());
            CreateWordReportCommand = new RelayCommand(CreateWordReport, () => Products.Any());
            ImportCsvCommand = new RelayCommand(OpenCsvFile);
            ImportJsonCommand = new RelayCommand(OpenJsonFile);
            ImportWordCommand = new RelayCommand(OpenWordFile);
            ClearCommand = new RelayCommand(ClearProducts, () => Products.Any());
            ExitCommand = new RelayCommand(ExitApplication);
        }

        public ObservableCollection<Product> Products
        {
            get => _products;
            set => SetProperty(ref _products, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public RelayCommand ImportCsvCommand { get; }
        public RelayCommand ImportJsonCommand { get; }
        public RelayCommand AggregateDataCommand { get; }
        public RelayCommand OpenExcelCommand { get; }
        public RelayCommand SaveExcelCommand { get; }
        public RelayCommand CreateExcelReportCommand { get; }
        public RelayCommand CreateWordReportCommand { get; }
        public RelayCommand ImportWordCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand ExitCommand { get; }

        private void OpenExcelFile()
        {
            var dlg = new OpenFileDialog { Filter = "Excel files|*.xlsx;*.xls" }; // создаём диалоговое окно
            if (dlg.ShowDialog() != true) return; // метод сразу завершает работу

            try
            {
                _currentExcelFile = dlg.FileName; // путь к выбранному файлу
                var list = _excelService.OpenExcel(_currentExcelFile, "A:D"); // открываем файл
                 foreach (var currentProd in list) Products.Add(currentProd); // все прочитанные товары из Excel в коллекцию Products
                StatusMessage = $"Загружено {Products.Count} записей из {_currentExcelFile}";
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
        private void OpenWordFile()
        {
            var dlg = new OpenFileDialog { Filter = "Word files|*.docx" };
            if (dlg.ShowDialog() != true) return;
            try
            {
                var data = _wordService.ImportFromWord(dlg.FileName);
                foreach (var p in data)
                    Products.Add(p);
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
        private void OpenCsvFile()
        {
            var dlg = new OpenFileDialog { Filter = "CSV|*.csv" };
            if (dlg.ShowDialog() != true) return;
            try
            {
                var data = _importService.ReadCsv(dlg.FileName);
                foreach (var p in data) Products.Add(p);
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
        private void OpenJsonFile()
        {
            var dlg = new OpenFileDialog { Filter = "JSON|*.json" };
            if (dlg.ShowDialog() != true) return;
            try
            {
                var data = _importService.ReadJson(dlg.FileName);
                foreach (var p in data) Products.Add(p);
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void SaveToExcel()
        {
            var dlg = new SaveFileDialog { Filter = "Excel files|*.xlsx", FileName = "products.xlsx" };
            if (dlg.ShowDialog() != true) return; // если отменили сохранение

            try
            {
                _excelService.SaveToExcel(dlg.FileName, Products.ToList());
                StatusMessage = $"Сохранено {Products.Count} записей в {dlg.FileName}";
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка сохранения: {ex.Message}"); }
        }

        private void CreateExcelReport()
        {
            var dlg = new SaveFileDialog { Filter = "Excel files|*.xlsx", FileName = "report.xlsx" };
            if (dlg.ShowDialog() != true) return;

            try
            {
                _excelService.CreateReport(dlg.FileName, Products.ToList());
                StatusMessage = $"Отчет Excel создан: {dlg.FileName}";
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка создания отчета: {ex.Message}"); }
        }

        private void CreateWordReport()
        {
            var dlg = new SaveFileDialog { Filter = "Word files|*.docx", FileName = "report.docx" };
            if (dlg.ShowDialog() != true) return;

            try
            {
                _wordService.CreateDocument(dlg.FileName, Products.ToList());
                StatusMessage = $"Word отчет из Excel создан: {dlg.FileName}";
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
        private void ClearProducts()
        {
            Products.Clear();
        }
        private void ExitApplication()
        {
            Application.Current.Shutdown();
        }
    }
}