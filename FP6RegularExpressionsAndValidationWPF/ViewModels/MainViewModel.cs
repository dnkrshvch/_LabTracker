using FP6RegularExpressionsAndValidationWPF.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FP6RegularExpressionsAndValidationWPF.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public event Action RequestClose;
        protected readonly IWindowService _windowService;
        protected readonly ValidationService _validationService = new ValidationService();
        protected readonly NotificationService _notificationService = new NotificationService();

        #region PROPERTIES
        private string _surnameName;
        public string SurnameName
        {
            get => _surnameName;
            set
            {
                _surnameName = value;
                OnPropertyChanged();
            }
        }

        private string _phoneNumber;
        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                _phoneNumber = value;
                OnPropertyChanged();
            }
        }

        private string _email;
        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
            }
        }

        private string _adress;
        public string Adress
        {
            get => _adress;
            set
            {
                _adress = value;
                OnPropertyChanged();
            }
        }

        public string Password { get; set; }

        public string ConfirmPassword { get; set; }
        #endregion

        public MainViewModel()
        {
            _windowService = new WindowService();
            SignUpCommand = new RelayCommand(SignUp);
            CloseCommand = new RelayCommand(() => RequestClose?.Invoke());
            ExitCommand = new RelayCommand(ExitApplication);
        }

        public ICommand SignUpCommand { get; }
        public ICommand CloseCommand { get; }
        public ICommand ExitCommand { get; }

        private void SignUp()
        {
            var error = _validationService.ValidateName(SurnameName) ??
                _validationService.ValidatePhone(PhoneNumber) ??
                _validationService.ValidateEmail(Email) ??
                _validationService.ValidatePassword(Password) ??
                _validationService.ValidateConfirm(Password, ConfirmPassword);

            if (error != null)
            {
                _notificationService.ShowNotification("Error", error);
                return;
            }
            _notificationService.ShowNotification("Success", "Registration completed!");
        }


        private void ExitApplication()
        {
            _windowService.ExitApplication();
        }
    }
}
