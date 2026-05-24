using FP1SerializationDataWPF.Service;
using FP1SerializationDataWPF.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace FP1SerializationDataWPF.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // сервисы для работы с бинарной и JSON сериализацией
        private readonly BinarySessionService _binaryService;
        private readonly JsonSessionService _jsonService;
        private readonly IWindowService _windowService;
        private string _binaryContent;
        private string _jsonContent;
        // активная ссесия пользователя
        private UserSession _currentSession;
        // все сессии для отображения в UI
        private ObservableCollection<UserSession> _sessions;
        // отображение сообщений пользователю
        private string _statusMessage;

        public event PropertyChangedEventHandler PropertyChanged; // об изменении свойства

        // конструктор
        public MainViewModel(BinarySessionService binaryService, JsonSessionService jsonService, IWindowService windowServise)
        {
            _windowService = windowServise;
            _binaryService = binaryService;
            _jsonService = jsonService;

            // текущая сессия значения по умолчанию
            CurrentSession = new UserSession
            {
                UserName = "User",
                IsAdmin = false,
                LoginTime = DateTime.Now,
                LastActivityTime = DateTime.Now
            };

            // создаём пустую коллекцию сессий
            Sessions = new ObservableCollection<UserSession>();

            // связи с кнопками
            SaveBinaryCommand = new RelayCommand(SaveBinary);
            SaveJsonCommand = new RelayCommand(SaveJson);
            LoadBinaryCommand = new RelayCommand(LoadBinary);
            LoadJsonCommand = new RelayCommand(LoadJson);
            ExitApplicationCommand = new RelayCommand(ExitApplication);
        }

        // свойства
        public UserSession CurrentSession
        {
            get => _currentSession;
            set { _currentSession = value; OnPropertyChanged(); }
        }

        public ObservableCollection<UserSession> Sessions
        {
            get => _sessions;
            set { _sessions = value; OnPropertyChanged(); }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }
        public string BinaryContent
        {
            get => _binaryContent;
            set { _binaryContent = value; OnPropertyChanged(); }
        }
        public string JsonContent
        {
            get => _jsonContent;
            set { _jsonContent = value; OnPropertyChanged(); }
        }

        // команды
        public ICommand SaveBinaryCommand { get; }
        public ICommand SaveJsonCommand { get; }
        public ICommand LoadBinaryCommand { get; }
        public ICommand LoadJsonCommand { get; }
        public ICommand ExitApplicationCommand { get; }

        private void SaveBinary()
        {
            try
            {
                // обновить время последней активности
                CurrentSession.LastActivityTime = DateTime.Now;

                // сохраняем через сервис
                _binaryService.SerializeBinary(CurrentSession);
                // отображаем в hex view
                var rawData = _binaryService.GetRawBinary();
                if (rawData != null)
                {
                    BinaryContent = string.Join(" ", rawData.Select(b => b.ToString("X2")));
                }
                // обновляем статус
                StatusMessage = "Binary файл сохранен";
            }
            catch (Exception ex)
            {
                // сообщение об ошибке
                StatusMessage = $"Ошибка при сохранении Binary: {ex.Message}";
            }
        }

        private void SaveJson()
        {
            try
            {
                CurrentSession.LastActivityTime = DateTime.Now;
                _jsonService.SaveJson(CurrentSession);
                JsonContent = _jsonService.GetRawJson() ?? "Нет данных";
                StatusMessage = "JSON файл сохранен";
            }
            catch (System.Exception ex)
            {
                StatusMessage = $"Ошибка при сохранении JSON: {ex.Message}";
            }
        }

        private void LoadBinary()
        {
            try
            {
                var list = _binaryService.DeserializeBinary();

                // в ObservableCollection для привязки
                Sessions = new ObservableCollection<UserSession>(list);
                if (list.Count > 0) CurrentSession = list[^1];
                BinaryContent = string.Join("\n", list.Select(s =>
                $"\n\nUserName: {s.UserName}, \nAdmin: {s.IsAdmin}, \nLogin: {s.LoginTime}, \nLast: {s.LastActivityTime}"));

                // обновляем статус
                StatusMessage = $"Binary данные загружены. Всего сессий: {list.Count}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка при загрузке Binary: {ex.Message}";
            }
        }

        private void LoadJson()
        {
            try
            {
                var list = _jsonService.LoadJson();
                Sessions = new ObservableCollection<UserSession>(list);
                if (list.Count > 0) CurrentSession = list[^1];
                JsonContent = string.Join("\n", list.Select(s =>
                $"\n\nUserName: {s.UserName}, \nAdmin: {s.IsAdmin}, \nLogin: {s.LoginTime}, \nLast: {s.LastActivityTime}"));

                StatusMessage = $"JSON данные загружены. Всего сессий: {list.Count}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка при загрузке JSON: {ex.Message}";
            }
        }

        private void ExitApplication()
        {
            _windowService.ExitApplication();
        }

        // Метод для уведомления об изменении свойств
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}