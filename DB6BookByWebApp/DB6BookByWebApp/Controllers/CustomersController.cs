using DB6BookByWebApp.Models;
using DB6BookByWebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace DB6BookByWebApp.Controllers
{
    public class CustomersController : Controller
    {
        private readonly DatabaseService _databaseService;

        public CustomersController(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        // GET: /Customers/Index - список всех покупателей (аналог showcustomers.php)
        public IActionResult Index()
        {
            try
            {
                var customers = _databaseService.GetAllCustomers();
                return View(customers);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка получения покупателей: " + ex.Message;
                return View(new List<Customer>());
            }
        }

        // GET: /Customers/Details/5 - детальная информация о покупателе
        public IActionResult Details(int id)
        {
            try
            {
                var customer = _databaseService.GetCustomerById(id);
                if (customer == null)
                {
                    return NotFound();
                }
                return View(customer);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка: " + ex.Message;
                return View("Error");
            }
        }

        // GET: /Customers/Add - показать форму добавления клиента
        public IActionResult Add()
        {
            return View();
        }

        // POST: /Customers/Add - обработать отправку формы
        [HttpPost]
        public IActionResult Add(Customer customer)
        {
            try
            {
                if (string.IsNullOrEmpty(customer.FirstName) || string.IsNullOrEmpty(customer.LastName) ||
                    string.IsNullOrEmpty(customer.Email))
                {
                    ViewBag.Error = "Пожалуйста, заполните обязательные поля (Имя, Фамилия, Email)";
                    return View(customer);
                }

                bool success = _databaseService.AddCustomer(customer);

                if (success)
                {
                    ViewBag.Success = "Клиент успешно добавлен!";
                    ViewBag.Customer = customer;
                    return View("AddSuccess", customer);
                }
                else
                {
                    ViewBag.Error = "Ошибка при добавлении клиента";
                    return View(customer);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка: " + ex.Message;
                return View(customer);
            }
        }

        // GET и POST в одном методе (как в PHP - один файл)
        public IActionResult Search(string searchtype = null, string searchterm = null)
        {
            // Если это POST запрос (есть параметры поиска)
            if (!string.IsNullOrEmpty(searchtype) && !string.IsNullOrEmpty(searchterm))
            {
                try
                {
                    var customers = _databaseService.SearchCustomers(searchtype, searchterm);
                    ViewBag.SearchType = searchtype;
                    ViewBag.SearchTerm = searchterm;
                    ViewBag.HasSearched = true;
                    return View(customers);
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Ошибка поиска: " + ex.Message;
                    ViewBag.HasSearched = true;
                    return View(new List<Customer>());
                }
            }

            // Если GET запрос - показываем форму
            ViewBag.HasSearched = false;
            return View(new List<Customer>());
        }
        // GET: /Customers/Manage - список клиентов с кнопками удаления/редактирования
        public IActionResult Manage()
        {
            try
            {
                var customers = _databaseService.GetAllCustomers();
                return View(customers);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка получения клиентов: " + ex.Message;
                return View(new List<Customer>());
            }
        }

        // POST: /Customers/Delete - удаление клиента
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                bool success = _databaseService.DeleteCustomer(id);
                if (success)
                {
                    TempData["Success"] = "Клиент успешно удален!";
                }
                else
                {
                    TempData["Error"] = "Клиент не найден";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ошибка удаления: " + ex.Message;
            }

            return RedirectToAction("Manage");
        }

        // GET: /Customers/Edit/{id} - показать форму редактирования
        public IActionResult Edit(int id)
        {
            try
            {
                var customer = _databaseService.GetCustomerById(id);
                if (customer == null)
                {
                    return NotFound();
                }
                return View(customer);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка: " + ex.Message;
                return View(new Customer());
            }
        }

        // POST: /Customers/Edit - обновление клиента
        [HttpPost]
        public IActionResult Edit(Customer customer)
        {
            try
            {
                if (string.IsNullOrEmpty(customer.FirstName) || string.IsNullOrEmpty(customer.LastName) ||
                    string.IsNullOrEmpty(customer.Email))
                {
                    ViewBag.Error = "Пожалуйста, заполните обязательные поля";
                    return View(customer);
                }

                bool success = _databaseService.UpdateCustomer(customer);

                if (success)
                {
                    TempData["Success"] = "Клиент успешно обновлен!";
                    return RedirectToAction("Manage");
                }
                else
                {
                    ViewBag.Error = "Ошибка при обновлении клиента";
                    return View(customer);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка: " + ex.Message;
                return View(customer);
            }
        }
    }
}