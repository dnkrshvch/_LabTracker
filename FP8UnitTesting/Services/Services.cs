using FP8UnitTesting.Models;

namespace FP8UnitTesting.Services
{
    // ─── Module 3.1 ───────────────────────────────────────────────
    public interface IPaymentGateway
    {
        bool Charge(string cardNumber, decimal amount);
    }

    public class PaymentResult
    {
        public bool Success { get; init; }
        public string Message { get; init; } = string.Empty;
    }

    public class PaymentProcessor
    {
        private readonly IPaymentGateway _gateway;

        public PaymentProcessor(IPaymentGateway gateway)
        {
            _gateway = gateway;
        }

        public PaymentResult ProcessPayment(string cardNumber, decimal amount)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
                return new PaymentResult { Success = false, Message = "Invalid card number." };

            if (amount <= 0)
                return new PaymentResult { Success = false, Message = "Amount must be positive." };

            bool charged = _gateway.Charge(cardNumber, amount);
            return charged
                ? new PaymentResult { Success = true, Message = "Payment successful." }
                : new PaymentResult { Success = false, Message = "Payment declined by gateway." };
        }
    }

    // ─── Module 3.2 ───────────────────────────────────────────────
    public interface INotificationService
    {
        void SendConfirmation(string email, string orderId);
    }

    public class OrderService
    {
        private readonly INotificationService _notificationService;

        public OrderService(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public void PlaceOrder(string customerEmail, string orderId)
        {
            if (string.IsNullOrWhiteSpace(customerEmail))
                throw new ArgumentException("Email required.", nameof(customerEmail));
            if (string.IsNullOrWhiteSpace(orderId))
                throw new ArgumentException("OrderId required.", nameof(orderId));

            _notificationService.SendConfirmation(customerEmail, orderId);
        }
    }

    // ─── Module 3.3 ───────────────────────────────────────────────
    public interface IUserRepository
    {
        void Add(User user);
        User FindById(int id);
        User FindByUsername(string username);
        IEnumerable<User> GetAll();
    }

    public class FakeUserRepository : IUserRepository
    {
        private readonly List<User> _store = new();

        public void Add(User user)
        {
            ArgumentNullException.ThrowIfNull(user);
            _store.Add(user);
        }

        public User FindById(int id) => _store.FirstOrDefault(u => u.Id == id);

        public User FindByUsername(string username) =>
            _store.FirstOrDefault(u => u.Username == username);

        public IEnumerable<User> GetAll() => _store.ToList();
    }

    public class UserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public void RegisterUser(User user)
        {
            ArgumentNullException.ThrowIfNull(user);
            if (string.IsNullOrWhiteSpace(user.Username))
                throw new ArgumentException("Username cannot be empty.");
            if (_repository.FindByUsername(user.Username) != null)
                throw new InvalidOperationException($"User '{user.Username}' already exists.");
            _repository.Add(user);
        }

        public User GetUser(int id) =>
            _repository.FindById(id) ?? throw new KeyNotFoundException($"User {id} not found.");
    }

    // ─── Module 5.1 ── refactored class ───────────────────────────
    public class OrderPriorityCalculator
    {
        public string GetPriority(int itemCount, bool isVip)
        {
            int score = CalculateScore(itemCount, isVip);
            return score switch
            {
                >= 10 => "High",
                >= 5  => "Medium",
                _     => "Low"
            };
        }

        private static int CalculateScore(int itemCount, bool isVip)
        {
            int score = itemCount * 2;
            if (isVip) score += 3;
            return score;
        }
    }
}
