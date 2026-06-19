using DB6BookByWebApp.Models;
using DB6BookByWebApp.Services;
using Microsoft.AspNetCore.Mvc; // Подключаем пространство имен для работы с MVC-контроллерами

namespace DB6BookByWebApp.Controllers
{
    public class BooksController : Controller
    {
        private readonly DatabaseService _databaseService; // Создаем класс контроллера Books, наследующий от базового Controller

        public BooksController(DatabaseService databaseService) // Конструктор контроллера, принимающий сервис БД
        {
            _databaseService = databaseService; // Сохраняем переданный сервис в приватное поле для использования в методах
        }

        // Главная страница со списком книг
        public IActionResult Index() // Метод действия, который будет вызван при обращении к /Books/Index
        {
            try
            {
                var books = _databaseService.GetAllBooks(); // Вызываем метод сервиса для получения всех книг из БД
                return View(books); // Возвращаем представление Index.cshtml и передаем в него список книг
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка подключения к базе данных: " + ex.Message; // Сохраняем сообщение об ошибке в ViewBag для отображения в представлении
                return View("Error"); // Возвращаем представление Error.cshtml (страницу с сообщением об ошибке)
            }
        }
        // Метод для отображения одной книги (аналог showbooks.php с параметром id)
        public IActionResult Details(int id) // id передается из URL (например, /Books/Details/1)
        {
            try
            {
                var book = _databaseService.GetBookById(id); // Получаем книгу по ID из БД

                if (book == null) // Если книга не найдена
                {
                    return NotFound(); // Возвращаем ошибку 404
                }

                return View(book); // Передаем книгу в представление Details.cshtml
            }
            catch (Exception ex) // Если произошла ошибка
            {
                ViewBag.Error = "Ошибка получения книги: " + ex.Message; // Сохраняем ошибку
                return View("Error"); // Показываем страницу ошибки
            }
        }

        // GET: /Books/Add - показать форму добавления книги
        public IActionResult Add()
        {
            return View(); // Показываем форму
        }

        // POST: /Books/Add - обработать отправку формы
        [HttpPost]
        public IActionResult Add(Book book)
        {
            try
            {
                // Проверяем, что все поля заполнены
                if (string.IsNullOrEmpty(book.Isbn) || string.IsNullOrEmpty(book.Author) ||
                    string.IsNullOrEmpty(book.Title) || book.Price <= 0)
                {
                    ViewBag.Error = "Пожалуйста, заполните все поля корректно";
                    return View(book);
                }

                // Добавляем книгу в БД
                bool success = _databaseService.AddBook(book);

                if (success)
                {
                    ViewBag.Success = "Книга успешно добавлена в базу данных!";
                    ViewBag.Book = book; // Передаем книгу для отображения
                    return View("AddSuccess", book); // Показываем страницу успеха
                }
                else
                {
                    ViewBag.Error = "Ошибка при добавлении книги";
                    return View(book);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка: " + ex.Message;
                return View(book);
            }
        }

        // GET: /Books/Search - показать форму поиска
        public IActionResult Search()
        {
            return View(); // Показываем форму поиска
        }

        // POST: /Books/Search - выполнить поиск
        [HttpPost]
        public IActionResult Search(string searchtype, string searchterm)
        {
            try
            {
                // Проверяем, что критерии поиска введены
                if (string.IsNullOrEmpty(searchtype) || string.IsNullOrEmpty(searchterm))
                {
                    ViewBag.Error = "Вы не ввели критерии поиска. Вернитесь назад и попробуйте еще раз";
                    return View("SearchResult", new List<Book>());
                }

                // Экранируем спецсимволы (аналог addslashes в PHP)
                string safeSearchTerm = searchterm.Replace("'", "''").Replace("\\", "\\\\");

                // Выполняем поиск
                var books = _databaseService.SearchBooks(searchtype, safeSearchTerm);

                ViewBag.SearchType = searchtype;
                ViewBag.SearchTerm = searchterm;

                return View("SearchResult", books);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка поиска: " + ex.Message;
                return View("SearchResult", new List<Book>());
            }
        }

        // GET: /Books/Manage - список книг с кнопками удаления/редактирования
        public IActionResult Manage()
        {
            try
            {
                var books = _databaseService.GetAllBooks();
                return View(books);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка получения книг: " + ex.Message;
                return View(new List<Book>());
            }
        }

        // POST: /Books/Delete - удаление книги
        [HttpPost]
        public IActionResult Delete(string id) // id = ISBN
        {
            try
            {
                bool success = _databaseService.DeleteBook(id);
                if (success)
                {
                    TempData["Success"] = "Книга успешно удалена!";
                }
                else
                {
                    TempData["Error"] = "Книга не найдена";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ошибка удаления: " + ex.Message;
            }

            return RedirectToAction("Manage");
        }

        // GET: /Books/Edit/{isbn} - показать форму редактирования
        public IActionResult Edit(string id)
        {
            try
            {
                var book = _databaseService.GetBookByIsbn(id);
                if (book == null)
                {
                    return NotFound();
                }
                return View(book);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка: " + ex.Message;
                return View(new Book());
            }
        }

        // POST: /Books/Edit - обновление книги
        [HttpPost]
        public IActionResult Edit(Book book)
        {
            try
            {
                if (string.IsNullOrEmpty(book.Isbn) || string.IsNullOrEmpty(book.Author) ||
                    string.IsNullOrEmpty(book.Title) || book.Price <= 0)
                {
                    ViewBag.Error = "Пожалуйста, заполните все поля корректно";
                    return View(book);
                }

                bool success = _databaseService.UpdateBook(book);

                if (success)
                {
                    TempData["Success"] = "Книга успешно обновлена!";
                    return RedirectToAction("Manage");
                }
                else
                {
                    ViewBag.Error = "Ошибка при обновлении книги";
                    return View(book);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка: " + ex.Message;
                return View(book);
            }
        }
    }
}
