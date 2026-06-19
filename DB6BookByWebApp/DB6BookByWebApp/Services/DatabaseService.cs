using DB6BookByWebApp.Models;
using MySql.Data.MySqlClient; // Подключаем библиотеку для работы с MySQL базой данных

namespace DB6BookByWebApp.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString; // Объявляем приватное поле только для чтения для хранения строки подключения к БД

        public DatabaseService(IConfiguration configuration) // Конструктор, принимающий конфигурацию приложения
        {
            // Получаем строку подключения из appsettings.json
            _connectionString = configuration.GetConnectionString("DefaultConnection") // Извлекаем строку подключения по ключу "DefaultConnection"
                ?? throw new InvalidOperationException("Connection string not found");
        }

        // Метод для получения всех книг
        public List<Book> GetAllBooks() 
        {
            var books = new List<Book>();  // Создаем пустой список для хранения книг, которые получим из БД

            using var connection = new MySqlConnection(_connectionString); // Создаем соединение с MySQL, using автоматически закроет его
            connection.Open(); // Открываем соединение с базой данных

            string query = "SELECT * FROM books"; // SQL запрос на выборку всех данных из таблицы books
            using var command = new MySqlCommand(query, connection); // Создаем команду для выполнения SQL запроса
            using var reader = command.ExecuteReader(); // Выполняем запрос и получаем reader для чтения результатов

            while (reader.Read())  // Цикл по всем строкам результата запроса
            {
                books.Add(new Book  // Добавляем новую книгу в список
                {
                    Id = reader.GetInt32("id"), // Читаем значение столбца id как Int32 и присваиваем свойству Id
                    Isbn = reader.GetString("isbn"),  // Читаем значение столбца isbn как строку и присваиваем свойству Isbn
                    Author = reader.GetString("author"), // Читаем значение столбца author как строку и присваиваем свойству Author
                    Title = reader.GetString("title"),
                    Price = reader.GetDecimal("price")
                });
            }

            return books; // Возвращаем заполненный список книг
        }

        // Метод для получения одной книги по ID (аналог SELECT * FROM books WHERE id = ?)
        public Book? GetBookById(int id)
        {
            Book? book = null; // Создаем переменную для хранения книги (пока null - книга не найдена)

            using var connection = new MySqlConnection(_connectionString); // Создаем соединение с БД
            connection.Open(); // Открываем соединение

            // SQL запрос с параметром (используем @id, чтобы избежать SQL инъекций)
            string query = "SELECT * FROM books WHERE id = @id";
            using var command = new MySqlCommand(query, connection); // Создаем команду
            command.Parameters.AddWithValue("@id", id); // Добавляем параметр id (защита от SQL инъекций)

            using var reader = command.ExecuteReader(); // Выполняем запрос

            if (reader.Read()) // Если книга найдена (есть хотя бы одна строка)
            {
                book = new Book // Создаем объект Book
                {
                    Id = reader.GetInt32("id"),       // Читаем ID
                    Isbn = reader.GetString("isbn"),  // Читаем ISBN
                    Author = reader.GetString("author"), // Читаем автора
                    Title = reader.GetString("title"),   // Читаем название
                    Price = reader.GetDecimal("price")   // Читаем цену
                };
            }

            return book; // Возвращаем книгу (или null, если не найдена)
        }

        // Метод для получения всех покупателей (аналог SELECT * FROM customers)
        public List<Customer> GetAllCustomers()
        {
            var customers = new List<Customer>(); // Создаем пустой список покупателей

            using var connection = new MySqlConnection(_connectionString); // Создаем соединение
            connection.Open(); // Открываем соединение

            string query = "SELECT * FROM customers"; // SQL запрос на выборку всех покупателей
            using var command = new MySqlCommand(query, connection); // Создаем команду
            using var reader = command.ExecuteReader(); // Выполняем запрос

            while (reader.Read()) // Цикл по всем строкам
            {
                customers.Add(new Customer // Добавляем покупателя в список
                {
                    Id = reader.GetInt32("id"),
                    FirstName = reader.GetString("first_name"),
                    LastName = reader.GetString("last_name"),
                    Email = reader.GetString("email"),
                    Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? "" : reader.GetString("phone"),
                    Address = reader.IsDBNull(reader.GetOrdinal("address")) ? "" : reader.GetString("address")
                });
            }

            return customers; // Возвращаем список
        }

        // Метод для получения одного покупателя по ID
        public Customer? GetCustomerById(int id)
        {
            Customer? customer = null;

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string query = "SELECT * FROM customers WHERE id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                customer = new Customer
                {
                    Id = reader.GetInt32("id"),
                    FirstName = reader.GetString("first_name"),
                    LastName = reader.GetString("last_name"),
                    Email = reader.GetString("email"),
                    Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? "" : reader.GetString("phone"),
                    Address = reader.IsDBNull(reader.GetOrdinal("address")) ? "" : reader.GetString("address")
                };
            }

            return customer;
        }

        public bool AddBook(Book book)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            // Параметризованный запрос для защиты от SQL инъекций
            string query = "INSERT INTO books (isbn, author, title, price) VALUES (@isbn, @author, @title, @price)";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@isbn", book.Isbn);
            command.Parameters.AddWithValue("@author", book.Author);
            command.Parameters.AddWithValue("@title", book.Title);
            command.Parameters.AddWithValue("@price", book.Price);

            int rowsAffected = command.ExecuteNonQuery(); // Выполняем INSERT
            return rowsAffected > 0; // Возвращаем true, если добавлено хотя бы одной строки
        }

        // Метод для поиска книг (SELECT с LIKE)
        public List<Book> SearchBooks(string searchType, string searchTerm)
        {
            var books = new List<Book>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            // Формируем запрос с LIKE (как в PHP)
            string query = $"SELECT * FROM books WHERE {searchType} LIKE @searchTerm";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%"); // Добавляем % для поиска

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                books.Add(new Book
                {
                    Id = reader.GetInt32("id"),
                    Isbn = reader.GetString("isbn"),
                    Author = reader.GetString("author"),
                    Title = reader.GetString("title"),
                    Price = reader.GetDecimal("price")
                });
            }

            return books;
        }

        // Метод для добавления нового клиента
        public bool AddCustomer(Customer customer)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string query = @"INSERT INTO customers (first_name, last_name, email, phone, address) 
                     VALUES (@firstName, @lastName, @email, @phone, @address)";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@firstName", customer.FirstName);
            command.Parameters.AddWithValue("@lastName", customer.LastName);
            command.Parameters.AddWithValue("@email", customer.Email);
            command.Parameters.AddWithValue("@phone", customer.Phone ?? "");
            command.Parameters.AddWithValue("@address", customer.Address ?? "");

            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        // Метод для поиска клиентов
        public List<Customer> SearchCustomers(string searchType, string searchTerm)
        {
            var customers = new List<Customer>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            // Определяем колонку для поиска (как в PHP)
            string columnName = searchType switch
            {
                "first_name" => "first_name",
                "last_name" => "last_name",
                "email" => "email",
                _ => "first_name"
            };

            string query = $"SELECT * FROM customers WHERE {columnName} LIKE @searchTerm";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                customers.Add(new Customer
                {
                    Id = reader.GetInt32("id"),
                    FirstName = reader.GetString("first_name"),
                    LastName = reader.GetString("last_name"),
                    Email = reader.GetString("email"),
                    Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? "" : reader.GetString("phone"),
                    Address = reader.IsDBNull(reader.GetOrdinal("address")) ? "" : reader.GetString("address")
                });
            }

            return customers;
        }

        // Дополнительно: метод для проверки подключения
        public bool TestConnection()
        {
            try
            {
                using var connection = new MySqlConnection(_connectionString); // Создаем соединение с MySQL
                connection.Open(); // Пытаемся открыть соединение
                return true; // Если дошли до этой строки - соединение успешно, возвращаем true
            }
            catch
            {
                return false;
            }
        }

        // Удаление книги по ISBN
        public bool DeleteBook(string isbn)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string query = "DELETE FROM books WHERE isbn = @isbn";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@isbn", isbn);

            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        // Обновление книги
        public bool UpdateBook(Book book)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string query = "UPDATE books SET author = @author, title = @title, price = @price WHERE isbn = @isbn";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@isbn", book.Isbn);
            command.Parameters.AddWithValue("@author", book.Author);
            command.Parameters.AddWithValue("@title", book.Title);
            command.Parameters.AddWithValue("@price", book.Price);

            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        // Получение книги по ISBN (для редактирования)
        public Book? GetBookByIsbn(string isbn)
        {
            Book? book = null;

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string query = "SELECT * FROM books WHERE isbn = @isbn";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@isbn", isbn);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                book = new Book
                {
                    Id = reader.GetInt32("id"),
                    Isbn = reader.GetString("isbn"),
                    Author = reader.GetString("author"),
                    Title = reader.GetString("title"),
                    Price = reader.GetDecimal("price")
                };
            }

            return book;
        }
        // Удаление клиента по ID
        public bool DeleteCustomer(int id)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string query = "DELETE FROM customers WHERE id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        // Обновление клиента
        public bool UpdateCustomer(Customer customer)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string query = @"UPDATE customers 
                     SET first_name = @firstName, 
                         last_name = @lastName, 
                         email = @email, 
                         phone = @phone, 
                         address = @address 
                     WHERE id = @id";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", customer.Id);
            command.Parameters.AddWithValue("@firstName", customer.FirstName);
            command.Parameters.AddWithValue("@lastName", customer.LastName);
            command.Parameters.AddWithValue("@email", customer.Email);
            command.Parameters.AddWithValue("@phone", customer.Phone ?? "");
            command.Parameters.AddWithValue("@address", customer.Address ?? "");

            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        // Получить все заказы
        public List<Orders> GetAllOrders()
        {
            var orders = new List<Orders>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string query = "SELECT * FROM orders ORDER BY order_date DESC";
            using var command = new MySqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                orders.Add(new Orders
                {
                    Id = reader.GetInt32("id"),
                    CustomerId = reader.GetInt32("customer_id"),
                    OrderDate = reader.GetDateTime("order_date"),
                    TotalAmount = reader.GetDecimal("total_amount"),
                    Status = reader.GetString("status")
                });
            }

            return orders;
        }

        // Получить заказ по ID
        public Orders? GetOrderById(int id)
        {
            Orders? order = null;

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string query = "SELECT * FROM orders WHERE id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                order = new Orders
                {
                    Id = reader.GetInt32("id"),
                    CustomerId = reader.GetInt32("customer_id"),
                    OrderDate = reader.GetDateTime("order_date"),
                    TotalAmount = reader.GetDecimal("total_amount"),
                    Status = reader.GetString("status")
                };
            }

            return order;
        }

        // Получить товары в заказе
        public List<OrderItem> GetOrderItemsByOrderId(int orderId)
        {
            var items = new List<OrderItem>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string query = @"SELECT oi.*, b.title, b.isbn 
                     FROM order_items oi
                     JOIN books b ON oi.book_id = b.id
                     WHERE oi.order_id = @orderId";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@orderId", orderId);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                items.Add(new OrderItem
                {
                    Id = reader.GetInt32("id"),
                    OrderId = reader.GetInt32("order_id"),
                    BookId = reader.GetInt32("book_id"),
                    Quantity = reader.GetInt32("quantity"),
                    Price = reader.GetDecimal("price"),
                    Book = new Book
                    {
                        Id = reader.GetInt32("book_id"),
                        Title = reader.GetString("title"),
                        Isbn = reader.GetString("isbn")
                    }
                });
            }

            return items;
        }

        // Создать новый заказ
        public int CreateOrder(int customerId, DateTime orderDate, List<SelectedBook> selectedBooks)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                // 1. Вычисляем общую сумму
                decimal totalAmount = 0;
                foreach (var item in selectedBooks)
                {
                    var book = GetBookById(item.BookId);
                    if (book != null)
                    {
                        totalAmount += book.Price * item.Quantity;
                    }
                }

                // 2. Вставляем заказ
                string orderQuery = @"INSERT INTO orders (customer_id, order_date, total_amount, status) 
                              VALUES (@customerId, @orderDate, @totalAmount, 'new');
                              SELECT LAST_INSERT_ID();";

                using var orderCommand = new MySqlCommand(orderQuery, connection, transaction);
                orderCommand.Parameters.AddWithValue("@customerId", customerId);
                orderCommand.Parameters.AddWithValue("@orderDate", orderDate);
                orderCommand.Parameters.AddWithValue("@totalAmount", totalAmount);

                int orderId = Convert.ToInt32(orderCommand.ExecuteScalar());

                // 3. Вставляем товары в заказ
                foreach (var item in selectedBooks)
                {
                    var book = GetBookById(item.BookId);
                    if (book != null)
                    {
                        string itemQuery = @"INSERT INTO order_items (order_id, book_id, quantity, price) 
                                     VALUES (@orderId, @bookId, @quantity, @price)";

                        using var itemCommand = new MySqlCommand(itemQuery, connection, transaction);
                        itemCommand.Parameters.AddWithValue("@orderId", orderId);
                        itemCommand.Parameters.AddWithValue("@bookId", item.BookId);
                        itemCommand.Parameters.AddWithValue("@quantity", item.Quantity);
                        itemCommand.Parameters.AddWithValue("@price", book.Price);

                        itemCommand.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
                return orderId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // Обновить статус заказа
        public bool UpdateOrderStatus(int orderId, int customerId, string status)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string query = "UPDATE orders SET customer_id = @customerId, status = @status WHERE id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", orderId);
            command.Parameters.AddWithValue("@customerId", customerId);
            command.Parameters.AddWithValue("@status", status);

            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        // Удалить заказ
        public bool DeleteOrder(int orderId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            // Сначала удаляются связанные записи в order_items (ON DELETE CASCADE)
            string query = "DELETE FROM orders WHERE id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", orderId);

            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        // Поиск заказов
        public List<Orders> SearchOrders(string searchType, string searchTerm)
        {
            var orders = new List<Orders>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            string query;
            if (searchType == "id")
            {
                query = "SELECT * FROM orders WHERE id = @searchTerm";
            }
            else if (searchType == "status")
            {
                query = "SELECT * FROM orders WHERE status LIKE @searchTerm";
            }
            else // customer_name
            {
                query = @"SELECT o.* FROM orders o
                  JOIN customers c ON o.customer_id = c.id
                  WHERE CONCAT(c.first_name, ' ', c.last_name) LIKE @searchTerm";
            }

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                orders.Add(new Orders
                {
                    Id = reader.GetInt32("id"),
                    CustomerId = reader.GetInt32("customer_id"),
                    OrderDate = reader.GetDateTime("order_date"),
                    TotalAmount = reader.GetDecimal("total_amount"),
                    Status = reader.GetString("status")
                });
            }

            return orders;
        }
    }
}
