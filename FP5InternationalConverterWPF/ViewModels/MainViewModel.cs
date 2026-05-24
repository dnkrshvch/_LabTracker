using FP5InternationalConverterWPF.Models;
using FP5InternationalConverterWPF.Services;
using System.Globalization;
using System.Windows;
using System.Windows.Input;

namespace FP5InternationalConverterWPF.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private double _inputValue;
        private double _outputValue;
        private UnitType _selectedFromUnit;
        private UnitType _selectedToUnit;
        private List<UnitType> _availableUnits;
        private string _errorMessage;
        private FinancialTransaction _currentTransaction;
        private string _financialReport;
        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
        private string _currentCultureName = "en-US";

        public MainViewModel()
        {
            _availableUnits = new List<UnitType> { UnitType.Meter, UnitType.Kilometer, UnitType.Mile, UnitType.Foot };

            ChangeLanguageCommand = new RelayCommand(ChangeLanguage);
            GenerateReportCommand = new RelayCommand(GenerateReport);
            ConvertCommand = new RelayCommand(Convert);

            CurrentTransaction = new FinancialTransaction
            {
                Amount = 1234567.89m,
                TransactionDate = DateTime.Now,
                Percentage = 0.1567
            };
        }

        public double InputValue
        {
            get => _inputValue;
            set
            {
                _inputValue = value;
                OnPropertyChanged();
                ErrorMessage = string.Empty;
            }
        }

        public double OutputValue
        {
            get => _outputValue;
            set
            {
                _outputValue = value;
                OnPropertyChanged();
            }
        }

        public UnitType SelectedFromUnit
        {
            get => _selectedFromUnit;
            set
            {
                _selectedFromUnit = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string CurrentCultureName
        {
            get => _currentCultureName;
            set
            {
                if (_currentCultureName != value)
                {
                    _currentCultureName = value;
                    OnPropertyChanged();
                }
            }
        }

        public UnitType SelectedToUnit
        {
            get => _selectedToUnit;
            set
            {
                _selectedToUnit = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public List<UnitType> AvailableUnits
        {
            get => _availableUnits;
            set
            {
                _availableUnits = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }

        public FinancialTransaction CurrentTransaction
        {
            get => _currentTransaction;
            set
            {
                _currentTransaction = value;
                OnPropertyChanged();
            }
        }

        public string FinancialReport
        {
            get => _financialReport;
            set
            {
                _financialReport = value;
                OnPropertyChanged();
            }
        }

        public ICommand ConvertCommand { get; }
        public ICommand ChangeLanguageCommand { get; }
        public ICommand GenerateReportCommand { get; }

        private void ChangeLanguage(object parameter)
        {
            if (parameter is string cultureCode)
            {
                LocalizationService.Instance.ChangeCulture(cultureCode);
                CurrentCultureName = CultureInfo.CurrentCulture.Name;

                GenerateReport(null);
                var temp = AvailableUnits;
                AvailableUnits = null; // сброс
                AvailableUnits = temp; // заново присвоить
            }
        }
        private string GetResource(string key)
        {
            return Application.Current.TryFindResource(key)?.ToString() ?? key;
        }

        private void Convert(object parameter)
        {
            try
            {
                double result = ConvertUnits(
                    InputValue,
                    SelectedFromUnit,
                    SelectedToUnit);

                OutputValue = result;
                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }
        private double ConvertUnits(double value, UnitType from, UnitType to)
        {
            double valueInMeters = from switch
            {
                UnitType.Meter => value,
                UnitType.Kilometer => value * 1000,
                UnitType.Mile => value * 1609.34,
                UnitType.Foot => value * 0.3048,
                _ => throw new InvalidOperationException("Unknown unit")
            };

            return to switch
            {
                UnitType.Meter => valueInMeters,
                UnitType.Kilometer => valueInMeters / 1000,
                UnitType.Mile => valueInMeters / 1609.34,
                UnitType.Foot => valueInMeters / 0.3048,
                _ => throw new InvalidOperationException("Unknown unit")
            };
        }

        private void GenerateReport(object parameter)
        {
            var culture = CultureInfo.CurrentCulture;

            string formattedAmount = CurrentTransaction.Amount.ToString("C", culture);
            string formattedDate = CurrentTransaction.TransactionDate.ToString("d", culture);
            string formattedPercentage = CurrentTransaction.Percentage.ToString("P", culture);

            FinancialReport =
                $"{GetResource("ReportTitle")} ({culture.Name}):\n" +
                $"{GetResource("ReportAmount")}: {formattedAmount}\n" +
                $"{GetResource("ReportDate")}: {formattedDate}\n" +
                $"{GetResource("ReportPercentage")}: {formattedPercentage}\n" +
                $"{GetResource("DecimalSeparator")}: '{culture.NumberFormat.NumberDecimalSeparator}'\n" +
                $"{GetResource("GroupSeparator")}: '{culture.NumberFormat.NumberGroupSeparator}'";
        }
    }
}