using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using FP8UnitTesting.Models;
using FP8UnitTesting.Services;

namespace FP8UnitTesting.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // ── Cart ─────────────────────────────────────────────────
        private readonly ShoppingCart _cart = new();
        public ObservableCollection<CartItem> CartItems { get; } = new();

        private string _itemName = string.Empty;
        public string ItemName
        {
            get => _itemName;
            set { _itemName = value; OnPropertyChanged(); }
        }

        private string _itemPrice = string.Empty;
        public string ItemPrice
        {
            get => _itemPrice;
            set { _itemPrice = value; OnPropertyChanged(); }
        }

        private string _itemQty = "1";
        public string ItemQty
        {
            get => _itemQty;
            set { _itemQty = value; OnPropertyChanged(); }
        }

        private decimal _cartTotal;
        public decimal CartTotal
        {
            get => _cartTotal;
            private set { _cartTotal = value; OnPropertyChanged(); }
        }

        // ── Discount ─────────────────────────────────────────────
        private bool _isMember;
        public bool IsMember
        {
            get => _isMember;
            set { _isMember = value; OnPropertyChanged(); }
        }

        private decimal _discountAmount;
        public decimal DiscountAmount
        {
            get => _discountAmount;
            private set { _discountAmount = value; OnPropertyChanged(); }
        }

        // ── Email validator ───────────────────────────────────────
        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        private string _emailResult = string.Empty;
        public string EmailResult
        {
            get => _emailResult;
            private set { _emailResult = value; OnPropertyChanged(); }
        }

        // ── Bank account ──────────────────────────────────────────
        private readonly BankAccount _account = new(1000m);
        public decimal AccountBalance => _account.Balance;

        private string _withdrawAmount = string.Empty;
        public string WithdrawAmount
        {
            get => _withdrawAmount;
            set { _withdrawAmount = value; OnPropertyChanged(); }
        }

        private string _bankMessage = string.Empty;
        public string BankMessage
        {
            get => _bankMessage;
            private set { _bankMessage = value; OnPropertyChanged(); }
        }

        // ── Grade ─────────────────────────────────────────────────
        private string _scoreInput = string.Empty;
        public string ScoreInput
        {
            get => _scoreInput;
            set { _scoreInput = value; OnPropertyChanged(); }
        }

        private string _gradeResult = string.Empty;
        public string GradeResult
        {
            get => _gradeResult;
            private set { _gradeResult = value; OnPropertyChanged(); }
        }

        // ── Prime ─────────────────────────────────────────────────
        private string _primeInput = string.Empty;
        public string PrimeInput
        {
            get => _primeInput;
            set { _primeInput = value; OnPropertyChanged(); }
        }

        private string _primeResult = string.Empty;
        public string PrimeResult
        {
            get => _primeResult;
            private set { _primeResult = value; OnPropertyChanged(); }
        }

        // ── Commands ──────────────────────────────────────────────
        public ICommand AddItemCommand { get; }
        public ICommand ClearCartCommand { get; }
        public ICommand ApplyDiscountCommand { get; }
        public ICommand ValidateEmailCommand { get; }
        public ICommand WithdrawCommand { get; }
        public ICommand CheckGradeCommand { get; }
        public ICommand CheckPrimeCommand { get; }

        public MainViewModel()
        {
            AddItemCommand = new RelayCommand(_ => AddItem());
            ClearCartCommand = new RelayCommand(_ => ClearCart());
            ApplyDiscountCommand = new RelayCommand(_ => ApplyDiscount());
            ValidateEmailCommand = new RelayCommand(_ => ValidateEmail());
            WithdrawCommand = new RelayCommand(_ => DoWithdraw());
            CheckGradeCommand = new RelayCommand(_ => CheckGrade());
            CheckPrimeCommand = new RelayCommand(_ => CheckPrime());
        }

        private void AddItem()
        {
            if (!decimal.TryParse(ItemPrice, out var price) || price < 0) return;
            if (!int.TryParse(ItemQty, out var qty) || qty <= 0) return;
            if (string.IsNullOrWhiteSpace(ItemName)) return;

            var item = new CartItem(ItemName, price, qty);
            _cart.AddItem(item);
            CartItems.Add(item);
            CartTotal = _cart.GetTotal();
            ItemName = string.Empty;
            ItemPrice = string.Empty;
            ItemQty = "1";
        }

        private void ClearCart()
        {
            _cart.Clear();
            CartItems.Clear();
            CartTotal = 0;
        }

        private void ApplyDiscount()
        {
            DiscountAmount = DiscountCalculator.CalculateDiscount(CartTotal, IsMember);
        }

        private void ValidateEmail()
        {
            EmailResult = EmailValidator.IsValid(Email) ? "✔ Valid email" : "✘ Invalid email";
        }

        private void DoWithdraw()
        {
            if (!decimal.TryParse(WithdrawAmount, out var amount)) return;
            try
            {
                _account.Withdraw(amount);
                BankMessage = $"Withdrawn {amount:C}. Balance: {_account.Balance:C}";
            }
            catch (InsufficientFundsException ex)
            {
                BankMessage = ex.Message;
            }
            OnPropertyChanged(nameof(AccountBalance));
        }

        private void CheckGrade()
        {
            if (!int.TryParse(ScoreInput, out var score))
            {
                GradeResult = "Enter a number 0–100";
                return;
            }
            try { GradeResult = $"Grade: {GradeCalculator.GetGrade(score)}"; }
            catch (ArgumentOutOfRangeException ex) { GradeResult = ex.Message; }
        }

        private void CheckPrime()
        {
            if (!int.TryParse(PrimeInput, out var n))
            {
                PrimeResult = "Enter an integer";
                return;
            }
            PrimeResult = MathUtils.IsPrime(n) ? $"{n} is PRIME" : $"{n} is NOT prime";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
