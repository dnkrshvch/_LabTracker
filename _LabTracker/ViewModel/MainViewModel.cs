using _LabTracker.Model;
using _LabTracker.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace _LabTracker.ViewModel
{
    internal class MainViewModel : BaseViewModel
    {
        private readonly IWindowService _windowService;
        private DisciplineItem _selectedDiscipline;

        public ObservableCollection<DisciplineItem> Disciplines { get; } = new()
        {
            new DisciplineItem
            {
                Name = "Алгоритмизация C/C++",
                Teacher = "Полубок Владислав Анатольевич",
                Labs = new()
                {
                    new TaskItem { Title = "#2 Программирование линейных и разветвляющихся вычислительных процессов", Number = "FA2Lab" },
                    new TaskItem { Title = "#3 Программирование циклических алгоритмов. Операторы цикла", Number = "FA3Lab" },
                    new TaskItem { Title = "#4 Циклические процессы. Связь массивов с указателями. Сортировка", Number = "FA4Lab" },
                    new TaskItem { Title = "#5 Циклические процессы с исп. многомерных массивов. Динамическое распределение памяти", Number = "FA5Lab" },
                    new TaskItem { Title = "#6 Строки и функции", Number = "FA6Lab" },
                    new TaskItem { Title = "#7 Функции для работы с файлами. Текстовый режим работы потока", Number = "FA7Lab" },
                    new TaskItem { Title = "#8 Программирование алгоритмов с использованием структур и файлов", Number = "FA8Lab" },
                    new TaskItem { Title = "#9 Однонаправленные списки. Двунаправленные списки", Number = "FA91Lab" },
                    new TaskItem { Title = "#10 Деревья", Number = "FA92Lab" },
                },
                Lectures = new()
                {
                    new TaskItem { Title = "Основное из лекций 1-8", Number = "FALec1-8" },
                    new TaskItem { Title = "ГОСТ ИСО 5807-85", Number = "FA" },
                },
                Konspects = new()
                {
                    new TaskItem { Title = "#2 Линейные и разветвляющиеся алгоритмы", Number = "FAK2" },
                    new TaskItem { Title = "#3 Циклические алгоритмы", Number = "FAK3" },
                },
                LabTasks = new()
                {
                    new TaskItem { Title = "#1 Разработка алгоритмов с помощью Microsoft Visio", Number = "FALab1" },
                    new TaskItem { Title = "#2 Программирование линейных и разветвляющихся вычислительных процессов", Number = "FALab2" },
                    new TaskItem { Title = "#3 Программирование циклических алгоритмов. Операторы цикла", Number = "FALab3" },
                    new TaskItem { Title = "#4 Циклические процессы. Связь массивов с указателями. Сортировка", Number = "FALab4" },
                    new TaskItem { Title = "#5 Циклические процессы с исп. многомерных массивов. Динамическое распределение памяти", Number = "FALab5" },
                    new TaskItem { Title = "#6 Строки и функции", Number = "FALab6" },
                    new TaskItem { Title = "#7 Функции для работы с файлами. Текстовый режим работы потока", Number = "FALab7" },
                    new TaskItem { Title = "#8 Программирование алгоритмов с использованием структур и файлов", Number = "FALab8" },
                    new TaskItem { Title = "#9-10 Однонаправленные списки. Двунаправленные списки. Деревья", Number = "FALab9" },
                },
                Reports = new()
                {
                    new TaskItem { Title = "Блок схемы", Number = "FARep1" },
                },
            },
            new DisciplineItem
            {
                Name = "Архитектура операционных систем",
                Teacher = "Горбачев Дмитрий Владимирович",
                Labs = new()
                {},
                Lectures = new()
                {
                    new TaskItem { Title = "Доп. материал - Диски", Number = "AOSLec1" },
                },
                Konspects = new()
                {

                },
                LabTasks = new()
                {
                    new TaskItem { Title = "#1 Интерфейс пользователя в консольном режиме", Number = "AOSLab1" },
                    new TaskItem { Title = "#2 Автоматизация работы в консоли с помощью командных файлов", Number = "AOSLab2" },
                    new TaskItem { Title = "#3 Управление системой. Реестр Windows XP", Number = "AOSLab3" },
                    new TaskItem { Title = "#4 Организация данных на дисках и файловые системы FAT", Number = "AOSLab4" },
                },
                Reports = new()
                {
                    new TaskItem { Title = "#1 Интерфейс пользователя в консольном режиме", Number = "AOSRep1" },
                    new TaskItem { Title = "#2 Автоматизация работы в консоли с помощью командных файлов", Number = "AOSRep2" },
                    new TaskItem { Title = "#3 Управление системой. Реестр Windows XP", Number = "AOSRep3" },
                    new TaskItem { Title = "#4 Организация данных на дисках и файловые системы FAT", Number = "AOSRep4" },
                    new TaskItem { Title = "#5 Организация многопоточности и управление памятью в Windows", Number = "AOSRep5" },
                },
            },
            new DisciplineItem
            {
                Name = "Основы C#",
                Teacher = "Станкевич Сергей Николаевич",
                Labs = new()
                {
                    new TaskItem { Title = "#1 Создание простой C#-программы", Number = "FPLab1" },
                    new TaskItem { Title = "#2 Создание и использование размерных типов данных", Number = "FPLab2" },
                    new TaskItem { Title = "#3 Использование выражений и исключений", Number = "FPLab3" },
                },
                Lectures = new()
                {
                    new TaskItem { Title = "Основы", Number = "" },
                },
                Konspects = new()
                {

                },
                LabTasks = new()
                {

                },
                Reports = new()
                {

                },

            },
            new DisciplineItem
            {
                Name = "Конструирование ПО на C#",
                Teacher = "Станкевич Сергей Николаевич --- Дополнительные задания",
                Labs = new()
                {
                    new TaskItem { Title = "#21 Сериализация данных приложения", Number = "FP1" },
                    new TaskItem { Title = "#22 Импорт-экспорт в формате Excel и Word", Number = "FP2" },
                    new TaskItem { Title = "#23 Вывод данных на печать", Number = "FP3" },
                    new TaskItem { Title = "#24 Логирование", Number = "FP4" },
                    new TaskItem { Title = "#25 Локализация и интернационализация", Number = "FP5" },
                    new TaskItem { Title = "#26 Обработка текста и регулярные выражения", Number = "FP6" },
                    new TaskItem { Title = "#28 Разработка Unit-тестов", Number = "FP8" },
                },
                Lectures = new()
                {

                },
                Konspects = new()
                {
                    new TaskItem { Title = "#21 Сериализация", Number = "FPK21" },
                },
                LabTasks = new()
                {
                    new TaskItem { Title = "Задание", Number = "FPZ1-8" },
                },
                Reports = new()
                {
                    new TaskItem { Title = "#27 Ведение документации разработчика", Number = "FPRep7" },
                },
            },
            new DisciplineItem
            {
                Name = "Основы проектирования баз данных",
                Teacher = "Голда Ольга Алексеевна",
                Labs = new()
                {
                    new TaskItem { Title = "#1 Создание WIN API приложений с графическим интерфейсом", Number = "DB6" },
                },
                Lectures = new()
                {

                },
                Konspects = new()
                {
                    new TaskItem { Title = "#3 Базовые команды SQL", Number = "DBK3" },
                },
                LabTasks = new()
                {
                },
                Reports = new()
                {

                },
            },
            new DisciplineItem
            {
                Name = "Основы визуального програмирования на C#",
                Teacher = "Желакович Ирина Миролюбовна",
                Labs = new()
                {
                    new TaskItem { Title = "#1 Калькулятор и конвертер", Number = "VT1" },
                    new TaskItem { Title = "#2-3 Карточка водителя и участника конференции", Number = "VT2" },
                    new TaskItem { Title = "#4 Лошадиные бега", Number = "VT4" },
                    new TaskItem { Title = "#5 Графический редактор", Number = "VT5" },
                    new TaskItem { Title = "#6 Разработка многопоточных приложений с графическим интерфейсом", Number = "VT6" },
                    new TaskItem { Title = "#7 Работа с базой данных в подключенном стиле", Number = "VT7" },
                    new TaskItem { Title = "#7 Работа с базой данных в подключенном стиле. Часть 2", Number = "VT72" },
                    new TaskItem { Title = "#8 Знакомство с технологией ADO.NET Entity Framework", Number = "VT8" },
                    new TaskItem { Title = "#9-10 Основы LINQ to Entities. Архитектура MVVM", Number = "VT9" },
                },
                Lectures = new()
                {
                    new TaskItem { Title = "Основы компоновки", Number = "" },
                },
                Konspects = new()
                {

                },
                LabTasks = new()
                {
                    new TaskItem { Title = "#1 Основы разметки. Калькулятор и конвертер", Number = "VTZ1" },
                    new TaskItem { Title = "#2 Элементы упраления. Создание карточки", Number = "VTZ2" },
                    new TaskItem { Title = "#3 Привязка данных и валидация. Создание карточки", Number = "VTZ3" },
                    new TaskItem { Title = "#4 Создание пользовательских элементов управления. Лошадиные бега", Number = "VTZ4" },
                    new TaskItem { Title = "#5 Меню, команды, диалоговые окна. Графический редактор", Number = "VTZ5" },
                    new TaskItem { Title = "#6 Разработка многопоточных приложений с графическим интерфейсом", Number = "VTZ6" },
                    new TaskItem { Title = "#7 Работа с базой данных в подключенном стиле", Number = "VTZ7" },
                    new TaskItem { Title = "#8 Знакомство с технологией ADO.NET Entity Framework", Number = "VTZ8" },
                    new TaskItem { Title = "#9-10 Основы LINQ to Entities. Архитектура MVVM", Number = "VTZ9" },
                },
            },
            new DisciplineItem
            {
                Name = "Системное программирование",
                Teacher = "Базылев Евгений Николаевич",
                Labs = new()
                {
                    new TaskItem { Title = "#1 Создание WIN API приложений с графическим интерфейсом", Number = "SP1" },
                    new TaskItem { Title = "#2 Обработка сообщений в Windows-приложении с графическим интерфейсом", Number = "SP2" },
                    new TaskItem { Title = "#3 Индивидуальное задание. Вариант 4.", Number = "SP3" },
                    new TaskItem { Title = "#4 Ресурсы Windows-приложений, создание и подключение ресурса меню", Number = "SP4" },
                    new TaskItem { Title = "#5 Ресурсы Windows-приложений, создание и подключение ресурса меню", Number = "SP5" },
                    new TaskItem { Title = "#6 Обработка сообщений мыши и клавиатуры", Number = "SP61" },
                    new TaskItem { Title = "#6 Обработка сообщений мыши и клавиатуры. Дополнительное задание", Number = "SP62" },
                    new TaskItem { Title = "#7 Графический вывод", Number = "SP7" },
                    new TaskItem { Title = "#8 Управление процессами в Win32 API", Number = "SP8" },
                    new TaskItem { Title = "#9 Управление потоками в Win32 API", Number = "SP9" },
                },
                Lectures = new()
                {

                },
                Konspects = new()
                {

                },
                LabTasks = new()
                {
                    new TaskItem { Title = "#3 Индивидуальное задание. Вариант 4.", Number = "SPZ3" },
                    new TaskItem { Title = "#4 Ресурсы Windows-приложений, создание и подключение ресурса меню", Number = "SPZ4" },
                    new TaskItem { Title = "#6 Обработка сообщений мыши и клавиатуры", Number = "SPZ6" },
                    new TaskItem { Title = "#7 Графический вывод", Number = "SPZ7" },
                    new TaskItem { Title = "#8 Управление процессами в Win32 API", Number = "SPZ8" },
                    new TaskItem { Title = "#9 Управление потоками в Win32 API", Number = "SPZ9" },
                },
                Reports = new()
                {

                },
            },
        };

        public DisciplineItem SelectedDiscipline
        {
            get => _selectedDiscipline;
            set
            {
                _selectedDiscipline = value;
                OnPropertyChanged();
            }
        }

        public ICommand OpenTaskCommand { get; }
        public ICommand OpenLectureCommand { get; }
        public ICommand ExitApplicationCommand { get; }

        public MainViewModel(IWindowService windowService)
        {
            _windowService = windowService ?? throw new ArgumentNullException(nameof(windowService));
            OpenTaskCommand = new RelayCommand(CodeWindow);
            OpenLectureCommand = new RelayCommand(LectureWindow);
            ExitApplicationCommand = new RelayCommand(_ => _windowService.ExitApplication());

            SelectedDiscipline = Disciplines[0]; // по умолчанию первая
        }

        private void CodeWindow(object parameter)
        {
            if (parameter is string s && !string.IsNullOrEmpty(s))
                _windowService.ShowCode(s);
            else
                _windowService.ShowMessage("Что-то пошло не так.");
        }

        private void LectureWindow(object parameter)
        {
            if (parameter is string s && !string.IsNullOrEmpty(s))
                _windowService.ShowLecture(s);
            else
                _windowService.ShowMessage("Что-то пошло не так.");
        }
    }
}