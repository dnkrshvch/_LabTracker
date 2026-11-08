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
                //первый семестр
                Name = "1 Алгоритмизация C/C++",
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
                    new TaskItem { Title = "#1 Основы алгоритмизации", Number = "FA1K" },
                    new TaskItem { Title = "#2 Базовые средства языка Си", Number = "FA2K" },
                    new TaskItem { Title = "#3 Обзор операций и базовых структур", Number = "FA3K" },
                    new TaskItem { Title = "#4 Операции передачи управления", Number = "FA4K" },
                    new TaskItem { Title = "#5 Функции и указатели", Number = "FA5K" },
                    new TaskItem { Title = "#6 Символьные строки", Number = "FA6K" },
                    new TaskItem { Title = "#7 Файлы", Number = "FA7K" },
                    new TaskItem { Title = "#8 Типы данных определяемые программистом", Number = "FA8K" },
                    new TaskItem { Title = "#9 Динамические структуры данных", Number = "FA9K" },
                    new TaskItem { Title = "ГОСТ ИСО 5807-85", Number = "FA" },
                },
                Konspects = new()
                {
                    new TaskItem { Title = "Основное из лекций 1-8", Number = "FA1-8K" },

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
                Name = "1 Архитектура операционных систем",
                Teacher = "Горбачев Дмитрий Владимирович",
                Labs = new()
                {},
                Lectures = new()
                {
                    new TaskItem { Title = "Доп. материал - Диски", Number = "AOSLec1" },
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
            // второй семестр
            new DisciplineItem
            {
                Name = "2 Основы программирования на языке C#",
                Teacher = "Станкевич Сергей Николаевич",
                Labs = new()
                {
                    new TaskItem { Title = "#1 Создание простой C#-программы", Number = "FPLab1" },
                    new TaskItem { Title = "#2 Создание и использование размерных типов данных", Number = "FPLab2" },
                    new TaskItem { Title = "#3 Использование выражений и исключений", Number = "FPLab3" },
                },
                Lectures = new()
                {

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
                Name = "2 Конструирование ПО на C#",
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
                Name = "2 Основы проектирования баз данных",
                Teacher = "Голда Ольга Алексеевна",
                Labs = new()
                {
                    new TaskItem { Title = "#6 Взаимодействие С# и MySqlю Вывод данных", Number = "DB6" },
                },
                Konspects = new()
                {
                    new TaskItem { Title = "Основное по лекциям 1-10", Number = "DBK1-10" },
                    new TaskItem { Title = "#3 Базовые команды SQL", Number = "DBK3" },
                },
                LabTasks = new()
                {
                    new TaskItem { Title = "#1 SQL Server - конструктор", Number = "DBZ1" },
                    new TaskItem { Title = "#2 SQL Server -  запросы", Number = "DBZ2" },
                    new TaskItem { Title = "#3 MySQL - Создание БД", Number = "DBZ3" },
                    new TaskItem { Title = "#4 MySQL - Простые запросы", Number = "DBZ4" },
                    new TaskItem { Title = "#5 MySQL - Сложные запросы", Number = "DBZ5" },
                    new TaskItem { Title = "#6 Взаимодействие С# и MySqlю Вывод данных", Number = "DBZ6" },
                    new TaskItem { Title = "#7 MySQL - Добавление данных", Number = "DBZ7" },
                    new TaskItem { Title = "#8 MySQL - удаление и добавление данных", Number = "DBZ8" },
                    new TaskItem { Title = "#9 Индивидуальное задание", Number = "DBZ9" },
                },
                Reports = new()
                {
                    new TaskItem { Title = "#1 SQL Server - конструктор", Number = "DBRep1" },
                    new TaskItem { Title = "#1 SQL Server - запросы", Number = "DBRep2" },
                    new TaskItem { Title = "#3 MySQL - Создание БД", Number = "DBRep3" },
                    new TaskItem { Title = "#4 MySQL - Простые запросы", Number = "DBRep4" },
                    new TaskItem { Title = "#5 MySQL - Сложные запросы", Number = "DBRep5" },
                    new TaskItem { Title = "#6 С#-Вывод данных из БД", Number = "DBRep6" },
                    new TaskItem { Title = "#7-8 Добавление данных", Number = "DBRep7" },
                    new TaskItem { Title = "#9 Индивидуальное задание", Number = "DBRep8" },
                },
            },
            // третий семестр
            new DisciplineItem
            {
                Name = "3 Средства визуального програмирования на C#",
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
                Name = "3 Системное программирование",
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
                    new TaskItem { Title = "#10 Управление потоками в Win32 API", Number = "SP10" },
                },
                LabTasks = new()
                {
                    new TaskItem { Title = "#1 Создание WIN приложения", Number = "SPZ1" },
                    new TaskItem { Title = "#2 Обработка сообщений", Number = "SPZ2" },
                    new TaskItem { Title = "#3 Индивидуальное задание. Вариант 4.", Number = "SPZ3" },
                    new TaskItem { Title = "#4 Ресурсы Windows-приложений, создание и подключение ресурса меню", Number = "SPZ4" },
                    new TaskItem { Title = "#6 Обработка сообщений мыши и клавиатуры", Number = "SPZ6" },
                    new TaskItem { Title = "#7 Графический вывод", Number = "SPZ7" },
                    new TaskItem { Title = "#8 Управление процессами в Win32 API", Number = "SPZ8" },
                    new TaskItem { Title = "#9 Управление потоками в Win32 API", Number = "SPZ9" },
                },
            },
            // четвертый семестр
             new DisciplineItem
             {
                Name = "4 Тестирование программного обеспечения",
                Teacher = "Ханько Андрей Викторович",
                Lectures = new()
                {
                    new TaskItem{Title="#1 Тестирование и его связь с жизненным циклом программного обеспечения", Number="TPOLec1"},
                    new TaskItem{Title="#1 Классификация тестирования", Number="TPODop2"},
                },
                LabTasks = new()
                {
                    new TaskItem{Title="#1 Составление плана процесса тестирования", Number="TPOZ1"},
                    new TaskItem{Title="#2 Разработка и оформление тестового сценария", Number="TPOZ2"},
                    new TaskItem{Title="#3 Оформление документации по результатам тестирования", Number="TPOZ3"},
                    new TaskItem{Title="#4 Тестирование приложения методом Белого Ящика", Number="TPOZ4"},
                    new TaskItem{Title="#5 Проведение тестированиия производительности", Number="TPOZ5"},
                },
                Reports = new()
                {
                    new TaskItem{Title="#1 Составление плана процесса тестирования", Number="TPORep1"},
                    new TaskItem{Title="#2 Разработка и оформление тестового сценария", Number="TPORep2"},
                    new TaskItem{Title="#3 Оформление документации по результатам тестирования", Number="TPORep3"},
                    new TaskItem{Title="#4 Тестирование приложения методом Белого Ящика", Number="TPORep4"},
                    new TaskItem{Title="#5 Проведение тестированиия производительности", Number="TPORep5"},
                },
             },
             new DisciplineItem
             {
                  Name = "4 Технология компонентного программирования",
                  Teacher = "Москалев Александр Анатольевич",
                  Labs = new()
                  {
                       new TaskItem { Title = "#1-2 Создание простого сервера и обеспечение само-регистрации", Number = "TKP1" },
                       new TaskItem { Title = "#3 Реализация проекта сервера на ATL. Visual Basic", Number = "TKP3VB" },
                       new TaskItem { Title = "#3 Реализация проекта сервера на ATL. C++", Number = "TKP3Cpp" },
                       new TaskItem { Title = "#3 Реализация проекта сервера на ATL. C#", Number = "TKP3CSharp" },
                  },
                  Lectures = new()
                  {
                       new TaskItem { Title = "Основы COM. Дейл Роджерсон", Number = "TKPM1" },
                       new TaskItem { Title = "#1 Основы понятия COM", Number = "TKPLec1" },
                       new TaskItem { Title = "#2 Принципы COM", Number = "TKPLec2" },
                       new TaskItem { Title = "#3 Интерфейсы", Number = "TKPLec3" },
                       new TaskItem { Title = "#4 Запрос интерфейса и время жизни компонентов", Number = "TKPLec4" },
                       new TaskItem { Title = "#5 Системная программная поддержка КОМ", Number = "TKPLec5" },
                       new TaskItem { Title = "#6 Создание компонентов. Фабрика класса", Number = "TKPLec6" },
                       new TaskItem { Title = "#7 Виды сервисов. Маршалинг. Язык описания интерфейсов", Number = "TKPLec7" },
                       new TaskItem { Title = "#8 Автоматизация. Диспетчерские и дуальные интерфейсы", Number = "TKPLec8" },
                       new TaskItem { Title = "#9 Библиотека активных шаблонов", Number = "TKPLec9" },
                       new TaskItem { Title = "#10 Разраборка клиентов автоматизации на различных языках", Number = "TKPLec10" },
                       new TaskItem { Title = "#11 Динамический интерфейс. Методы и свойства", Number = "TKPLec11" },
                       new TaskItem { Title = "#12 Обработка ошибок и отладка в COM", Number = "TKPLec12" },
                  },
                  Konspects = new()
                  { },
                  LabTasks = new()
                  {
                      new TaskItem { Title = "#1 Создание простого сервера и клиента COM средствами C++", Number = "TKPZ1" },
                      new TaskItem { Title = "#2 Обеспечение само-регистрации COM-компонента в реестре", Number = "TKPZ2" },
                      new TaskItem { Title = "#3 Реализация проекта сервера автоматизации на ATL", Number = "TKPZ3" },
                  },
                  Reports = new()
                  {
                      new TaskItem { Title = "#1 Создание простого сервера и клиента COM средствами C++", Number = "TKPRep1" },
                      new TaskItem { Title = "#2 Обеспечение само-регистрации COM-компонента в реестре", Number = "TKPRep2" },
                  },
             },
             new DisciplineItem
             {
                   Name = "4 Веб-программирование",
                   Teacher = "Гламадзин И.И.",
                   Labs = new()
                   {

                   },
                   Lectures = new()
                   {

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
                    Name = "4 Информационный дизайн и юзабилити",
                    Teacher = "Кошман Виктория",
                    Lectures = new()
                    {
                        new TaskItem { Title = "#1 Юзабили. Введение", Number = "IDULec1" },
                        new TaskItem { Title = "#2 Память и внимание в контексте Юзабилити", Number = "IDULec2" },
                    },
                    LabTasks = new()
                    {
                        new TaskItem { Title = "#1 Паттерны в интерфейсах", Number = "IDUZ1" },
                    },
                    Reports = new()
                    {
                        new TaskItem { Title = "#1 Паттерны в интерфейсах", Number = "IDURep1" },
                    },
             },
             // прочее
             new DisciplineItem
             {
                    Name = "5 Дипломная, курсовая и прочие работы",
                    Teacher = "",
                    Lectures = new()
                    {
                        new TaskItem { Title = "#1 Технические средства ИС. Логические и структурные основы цифровых устройств", Number = "TSIS1" },
                        new TaskItem { Title = "#2 Технические средства ИС. Основы компьютерной техники", Number = "TSIS2" },

                    },
                    LabTasks = new()
                    {
                        new TaskItem { Title = "#1 Компьютерные сети. Switching arp console l2 security", Number = "KC1" },
                        new TaskItem { Title = "#2 Компьютерные сети. VLAN 0321", Number = "KC2" },
                        new TaskItem { Title = "#3 Компьютерные сети. NAT", Number = "KC3" },
                    },
                    Reports = new()
                    {
                        new TaskItem { Title = "#1 Идеология. Основные виды идеологии", Number = "PR1" },
                        new TaskItem { Title = "#2 Управление разработкой ПО. Трудовой договор", Number = "URPO1" },
                        new TaskItem { Title = "#2 Охрана труда. Трудовой договор", Number = "PR2" },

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