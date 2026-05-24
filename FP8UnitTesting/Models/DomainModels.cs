namespace FP8UnitTesting.Models
{
    // ─── Module 1.1 ───────────────────────────────────────────────
    public static class DiscountCalculator
    {
        //  15 %, заказы ≥ 100 получают 10 %, другие 0 %.
        public static decimal CalculateDiscount(decimal orderTotal, bool isMember)
        {
            if (orderTotal < 0)
                throw new ArgumentOutOfRangeException(nameof(orderTotal), "Order total cannot be negative.");

            if (isMember)
                return orderTotal * 0.15m;

            if (orderTotal >= 100m)
                return orderTotal * 0.10m;

            return 0m;
        }
    }

    // ─── Module 1.2 ───────────────────────────────────────────────
    public class CartItem
    {
        public string Name { get; }
        public decimal Price { get; }
        public int Quantity { get; }

        public CartItem(string name, decimal price, int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));
            if (price < 0) throw new ArgumentOutOfRangeException(nameof(price));
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public decimal Subtotal => Price * Quantity;
    }

    public class ShoppingCart
    {
        private readonly List<CartItem> _items = new();

        public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

        public void AddItem(CartItem item)
        {
            ArgumentNullException.ThrowIfNull(item);
            _items.Add(item);
        }

        public decimal GetTotal() => _items.Sum(i => i.Subtotal);

        public void Clear() => _items.Clear();
    }

    // ─── Module 1.3 ───────────────────────────────────────────────
    public static class EmailValidator
    {
        public static bool IsValid(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            var parts = email.Split('@');
            if (parts.Length != 2) return false;
            var local = parts[0];
            var domain = parts[1];
            return local.Length > 0 && domain.Contains('.') && domain.Length > 2;
        }
    }

    // ─── Module 2.1 ───────────────────────────────────────────────
    public class InsufficientFundsException : Exception
    {
        public decimal Requested { get; }
        public decimal Available { get; }

        public InsufficientFundsException(decimal requested, decimal available)
            : base($"Cannot withdraw {requested:C}. Available: {available:C}.")
        {
            Requested = requested;
            Available = available;
        }
    }

    public class BankAccount
    {
        public decimal Balance { get; private set; }

        public BankAccount(decimal initialBalance)
        {
            if (initialBalance < 0)
                throw new ArgumentOutOfRangeException(nameof(initialBalance));
            Balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (amount > Balance)
                throw new InsufficientFundsException(amount, Balance);
            Balance -= amount;
        }
    }

    // ─── Module 2.2 ───────────────────────────────────────────────
    public static class GradeCalculator
    {
        // 0-59 = F, 60-69 = D, 70-79 = C, 80-89 = B, 90-100 = A
        public static string GetGrade(int score)
        {
            if (score < 0 || score > 100)
                throw new ArgumentOutOfRangeException(nameof(score), "Score must be 0–100.");
            return score switch
            {
                >= 90 => "A",
                >= 80 => "B",
                >= 70 => "C",
                >= 60 => "D",
                _ => "F"
            };
        }
    }

    // ─── Module 4.1 ───────────────────────────────────────────────
    public static class MathUtils
    {
        public static bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;
            for (int i = 3; i * i <= n; i += 2)
                if (n % i == 0) return false;
            return true;
        }
    }

    // ─── Module 3.3 / 4.2 ─────────────────────────────────────────
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
