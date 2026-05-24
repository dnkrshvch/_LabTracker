using FP5InternationalConverterWPF.Models;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Data;

namespace FP5InternationalConverterWPF.Services
{
    // сервис локализации — отвечает за смену языка/культуры приложения
    public class LocalizationService
    {
        // Singleton — один экземпляр на всё приложение
        public static LocalizationService Instance { get; } = new LocalizationService();

        // закрытый конструктор, чтобы нельзя было создать другой экземпляр
        private LocalizationService() { }

        // метод для смены культуры по коду (например "en-US", "ru-RU")
        public void ChangeCulture(string cultureCode)
        {
            // создаём объект культуры на основе кода
            var culture = new CultureInfo(cultureCode);

            // влияет на формат чисел, дат, валюты
            Thread.CurrentThread.CurrentCulture = culture;
            // влияет на ресурсы строк (тексты UI)
            Thread.CurrentThread.CurrentUICulture = culture;

            // создаём новый ResourceDictionary для выбранного языка
            var dict = new ResourceDictionary();

            // выбираем XAML-файл с локализованными строками
            switch (cultureCode)
            {
                case "ru-RU":
                    dict.Source = new Uri("Resources/Strings.ru-RU.xaml", UriKind.Relative);
                    break;
                case "de-DE":
                    dict.Source = new Uri("Resources/Strings.de-DE.xaml", UriKind.Relative);
                    break;
                default:
                    dict.Source = new Uri("Resources/Strings.en-US.xaml", UriKind.Relative);
                    break;
            }

            // очищаем все предыдущие словари ресурсов, чтобы не было конфликтов
            Application.Current.Resources.MergedDictionaries.Clear();
            // добавляем выбранный словарь ресурсов в приложение
            Application.Current.Resources.MergedDictionaries.Add(dict);
        }
    }
    // конвертер UnitType → строка для UI
    public class UnitTypeToStringConverter : IValueConverter
    {
        // метод для конвертации значения в строку для отображения
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // проверяем, что значение действительно UnitType
            if (value is UnitType unit)
            {
                string key = unit.ToString(); // получаем строку ключа
                // если текущие ресурсы приложения содержат этот ключ, возвращаем переведённое значение
                if (Application.Current.Resources.Contains(key))
                    return Application.Current.Resources[key].ToString();

                // иначе возвращаем ключ как есть (англ вариант)
                return key;
            }

            // если value не UnitType, просто возвращаем строковое представление
            return value?.ToString();
        }

        // метод для обратного преобразования (не нужен, поэтому выбрасываем исключение)
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}