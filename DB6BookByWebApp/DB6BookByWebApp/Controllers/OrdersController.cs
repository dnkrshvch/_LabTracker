using DB6BookByWebApp.Models;
using DB6BookByWebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace DB6BookByWebApp.Controllers
{
    public class OrdersController : Controller
    {
        private readonly DatabaseService _databaseService;

        public OrdersController(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        // GET: /Orders/Index - список всех заказов
        public IActionResult Index()
        {
            try
            {
                var orders = _databaseService.GetAllOrders();
                var orderViewModels = new List<OrderViewModel>();

                foreach (var order in orders)
                {
                    var customer = _databaseService.GetCustomerById(order.CustomerId);
                    orderViewModels.Add(new OrderViewModel
                    {
                        Id = order.Id,
                        CustomerId = order.CustomerId,
                        CustomerName = customer != null ? $"{customer.FirstName} {customer.LastName}" : "Неизвестен",
                        OrderDate = order.OrderDate,
                        TotalAmount = order.TotalAmount,
                        Status = order.Status
                    });
                }

                return View(orderViewModels);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка получения заказов: " + ex.Message;
                return View(new List<OrderViewModel>());
            }
        }

        // GET: /Orders/Details/5 - детальная информация о заказе
        public IActionResult Details(int id)
        {
            try
            {
                var order = _databaseService.GetOrderById(id);
                if (order == null)
                {
                    return NotFound();
                }

                var customer = _databaseService.GetCustomerById(order.CustomerId);
                var items = _databaseService.GetOrderItemsByOrderId(id);

                var viewModel = new OrderViewModel
                {
                    Id = order.Id,
                    CustomerId = order.CustomerId,
                    CustomerName = customer != null ? $"{customer.FirstName} {customer.LastName}" : "Неизвестен",
                    OrderDate = order.OrderDate,
                    TotalAmount = order.TotalAmount,
                    Status = order.Status,
                    Items = items.Select(item => new OrderItemViewModel
                    {
                        BookTitle = item.Book?.Title ?? "Неизвестно",
                        BookIsbn = item.Book?.Isbn ?? "",
                        Quantity = item.Quantity,
                        Price = item.Price
                    }).ToList()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка: " + ex.Message;
                return View("Error");
            }
        }

        // GET: /Orders/Add - показать форму добавления заказа
        public IActionResult Add()
        {
            try
            {
                var viewModel = new AddOrderViewModel
                {
                    Customers = _databaseService.GetAllCustomers(),
                    Books = _databaseService.GetAllBooks(),
                    OrderDate = DateTime.Today
                };
                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка: " + ex.Message;
                return View(new AddOrderViewModel());
            }
        }

        // POST: /Orders/Add - обработать отправку формы
        [HttpPost]
        public IActionResult Add(int customerId, DateTime orderDate, List<int> bookIds, List<int> quantities)
        {
            try
            {
                if (string.IsNullOrEmpty(customerId.ToString()) || customerId <= 0)
                {
                    ViewBag.Error = "Пожалуйста, выберите покупателя";
                    return RedirectToAction("Add");
                }

                // Собираем выбранные книги
                var selectedBooks = new List<SelectedBook>();
                for (int i = 0; i < bookIds.Count; i++)
                {
                    if (bookIds[i] > 0 && quantities[i] > 0)
                    {
                        selectedBooks.Add(new SelectedBook
                        {
                            BookId = bookIds[i],
                            Quantity = quantities[i]
                        });
                    }
                }

                if (selectedBooks.Count == 0)
                {
                    ViewBag.Error = "Добавьте хотя бы одну книгу в заказ";
                    return RedirectToAction("Add");
                }

                // Создаем заказ
                int orderId = _databaseService.CreateOrder(customerId, orderDate, selectedBooks);

                // Получаем созданный заказ для отображения
                var order = _databaseService.GetOrderById(orderId);
                var customer = _databaseService.GetCustomerById(order.CustomerId);
                var items = _databaseService.GetOrderItemsByOrderId(orderId);

                var viewModel = new OrderViewModel
                {
                    Id = order.Id,
                    CustomerId = order.CustomerId,
                    CustomerName = customer != null ? $"{customer.FirstName} {customer.LastName}" : "Неизвестен",
                    OrderDate = order.OrderDate,
                    TotalAmount = order.TotalAmount,
                    Status = order.Status,
                    Items = items.Select(item => new OrderItemViewModel
                    {
                        BookTitle = item.Book?.Title ?? "Неизвестно",
                        BookIsbn = item.Book?.Isbn ?? "",
                        Quantity = item.Quantity,
                        Price = item.Price
                    }).ToList()
                };

                ViewBag.Success = "Заказ успешно создан!";
                return View("AddSuccess", viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка создания заказа: " + ex.Message;
                return RedirectToAction("Add");
            }
        }

        // GET и POST в одном методе (поиск)
        public IActionResult Search(string searchtype = null, string searchterm = null)
        {
            if (!string.IsNullOrEmpty(searchtype) && !string.IsNullOrEmpty(searchterm))
            {
                try
                {
                    var orders = _databaseService.SearchOrders(searchtype, searchterm);
                    var orderViewModels = new List<OrderViewModel>();

                    foreach (var order in orders)
                    {
                        var customer = _databaseService.GetCustomerById(order.CustomerId);
                        orderViewModels.Add(new OrderViewModel
                        {
                            Id = order.Id,
                            CustomerId = order.CustomerId,
                            CustomerName = customer != null ? $"{customer.FirstName} {customer.LastName}" : "Неизвестен",
                            OrderDate = order.OrderDate,
                            TotalAmount = order.TotalAmount,
                            Status = order.Status
                        });
                    }

                    ViewBag.SearchType = searchtype;
                    ViewBag.SearchTerm = searchterm;
                    ViewBag.HasSearched = true;
                    return View(orderViewModels);
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Ошибка поиска: " + ex.Message;
                    ViewBag.HasSearched = true;
                    return View(new List<OrderViewModel>());
                }
            }

            ViewBag.HasSearched = false;
            return View(new List<OrderViewModel>());
        }

        // GET: /Orders/Manage - список заказов с кнопками удаления/редактирования
        public IActionResult Manage()
        {
            try
            {
                var orders = _databaseService.GetAllOrders();
                var orderViewModels = new List<OrderViewModel>();

                foreach (var order in orders)
                {
                    var customer = _databaseService.GetCustomerById(order.CustomerId);
                    orderViewModels.Add(new OrderViewModel
                    {
                        Id = order.Id,
                        CustomerId = order.CustomerId,
                        CustomerName = customer != null ? $"{customer.FirstName} {customer.LastName}" : "Неизвестен",
                        OrderDate = order.OrderDate,
                        TotalAmount = order.TotalAmount,
                        Status = order.Status
                    });
                }

                return View(orderViewModels);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка получения заказов: " + ex.Message;
                return View(new List<OrderViewModel>());
            }
        }

        // POST: /Orders/Delete - удаление заказа
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                bool success = _databaseService.DeleteOrder(id);
                if (success)
                {
                    TempData["Success"] = $"Заказ #{id} успешно удален!";
                }
                else
                {
                    TempData["Error"] = "Заказ не найден";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ошибка удаления: " + ex.Message;
            }

            return RedirectToAction("Manage");
        }

        // GET: /Orders/Edit/{id} - показать форму редактирования
        public IActionResult Edit(int id)
        {
            try
            {
                var order = _databaseService.GetOrderById(id);
                if (order == null)
                {
                    return NotFound();
                }

                var customer = _databaseService.GetCustomerById(order.CustomerId);
                var items = _databaseService.GetOrderItemsByOrderId(id);

                var viewModel = new EditOrderViewModel
                {
                    Id = order.Id,
                    CustomerId = order.CustomerId,
                    CustomerName = customer != null ? $"{customer.FirstName} {customer.LastName}" : "Неизвестен",
                    OrderDate = order.OrderDate,
                    Status = order.Status,
                    Customers = _databaseService.GetAllCustomers(),
                    CurrentItems = items.Select(item => new OrderItemEditModel
                    {
                        BookId = item.BookId,
                        BookTitle = item.Book?.Title ?? "Неизвестно",
                        Quantity = item.Quantity,
                        Price = item.Price
                    }).ToList()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка: " + ex.Message;
                return View(new EditOrderViewModel());
            }
        }

        // POST: /Orders/Edit - обновление заказа
        [HttpPost]
        public IActionResult Edit(int id, int customerId, string status)
        {
            try
            {
                if (customerId <= 0)
                {
                    ViewBag.Error = "Пожалуйста, выберите покупателя";
                    return RedirectToAction("Edit", new { id });
                }

                bool success = _databaseService.UpdateOrderStatus(id, customerId, status);

                if (success)
                {
                    TempData["Success"] = $"Заказ #{id} успешно обновлен!";
                    return RedirectToAction("Manage");
                }
                else
                {
                    ViewBag.Error = "Ошибка при обновлении заказа";
                    return RedirectToAction("Edit", new { id });
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ошибка: " + ex.Message;
                return RedirectToAction("Edit", new { id });
            }
        }
    }
}