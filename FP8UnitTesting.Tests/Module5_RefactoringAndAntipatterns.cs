using FP8UnitTesting.Services;
using Xunit;

namespace FP8UnitTesting.Tests
{
    // ══════════════════════════════════════════════════════════════════
    // МОДУЛЬ 5 — Рефакторинг и поддержка тестов
    // ══════════════════════════════════════════════════════════════════

    // ── Задание 5.1 ── Тест проверяет ПОВЕДЕНИЕ, а не реализацию ──
    //
    // Ситуация:
    //   OrderPriorityCalculator.GetPriority() публично возвращает "High"/"Medium"/"Low".
    //   Внутри, метод CalculateScore() был изменён (v1: VIP +5 → v2: VIP +3, item weight *2).
    //   Тест написан через публичный API — поэтому рефакторинг не сломал его.
    //
    // ПЛОХОЙ тест (закомментирован как пример антипаттерна):
    //   Assert.Equal(15, calculator.CalculateScore(5, true));  // ← привязан к приватному методу!
    //
    // ХОРОШИЙ тест — проверяет только публичный контракт:

    public class OrderPriorityCalculatorTests
    {
        private readonly OrderPriorityCalculator _calc = new();

        [Fact]
        public void GetPriority_ManyItemsVip_ReturnsHigh()
        {
            // Arrange: 5 items × 2 + 3 (vip) = 13 → "High"
            // Act
            string priority = _calc.GetPriority(itemCount: 5, isVip: true);
            // Assert — we check the LABEL, not the numeric score
            Assert.Equal("High", priority);
        }

        [Fact]
        public void GetPriority_FewItemsNonVip_ReturnsLow()
        {
            // 1 item × 2 + 0 = 2 → "Low"
            Assert.Equal("Low", _calc.GetPriority(1, false));
        }

        [Fact]
        public void GetPriority_MediumItemsNonVip_ReturnsMedium()
        {
            // 3 items × 2 = 6 → "Medium"
            Assert.Equal("Medium", _calc.GetPriority(3, false));
        }

        [Fact]
        public void GetPriority_HighThresholdExact_ReturnsHigh()
        {
            // 5 items × 2 = 10 → "High" (exactly at boundary)
            Assert.Equal("High", _calc.GetPriority(5, false));
        }

        [Fact]
        public void GetPriority_MediumThresholdExact_ReturnsMedium()
        {
            // 2 items × 2 + 3 (vip) = 7 → "Medium"  [non-vip boundary: 3*2=6 ≥5]
            Assert.Equal("Medium", _calc.GetPriority(3, false));
        }
    }

    // ══════════════════════════════════════════════════════════════════
    // ЗАДАНИЕ 5.2 — Демонстрация тестов-антипаттернов с исправлениями
    //
    // Каждый класс ниже содержит:
    //   (A) Плохой тест — закомментирован с объяснением ПОЧЕМУ он плохой
    //   (B) Хороший тест — исправленная версия
    // ══════════════════════════════════════════════════════════════════

    /// <summary>
    /// АНТИПАТТЕРН 1: "Хрупкий тест" (Brittle Test)
    /// Тест завязан на конкретное сообщение об ошибке или внутренний порядок вывода.
    /// При любом изменении текста исключения тест ломается, хотя поведение не изменилось.
    /// </summary>
    public class AntiBrittleTest
    {
        // ── (A) ПЛОХОЙ тест ────────────────────────────────────────
        // [Fact] public void Bad_Withdraw_ThrowsWithExactMessage()
        // {
        //     var account = new BankAccount(50m);
        //     var ex = Assert.Throws<InsufficientFundsException>(() => account.Withdraw(200m));
        //     // Привязан к точной строке — при малейшем изменении формата упадёт!
        //     Assert.Equal("Cannot withdraw $200.00. Available: $50.00.", ex.Message);
        // }

        // ── (B) ХОРОШИЙ тест ───────────────────────────────────────
        // Проверяет смысл (тип + поля), а не форматирование строки.
        [Fact]
        public void Good_Withdraw_ThrowsInsufficientFundsExceptionWithCorrectData()
        {
            // Arrange
            var account = new FP8UnitTesting.Models.BankAccount(50m);

            // Act
            var ex = Assert.Throws<FP8UnitTesting.Models.InsufficientFundsException>(
                () => account.Withdraw(200m));

            // Assert — проверяем семантику, не строку
            Assert.Equal(200m, ex.Requested);
            Assert.Equal(50m,  ex.Available);
        }
    }

    /// <summary>
    /// АНТИПАТТЕРН 2: "Тест-мегаметод" (God Test / Test Mega Method)
    /// Один тест проверяет слишком много вещей: при падении непонятно, что именно сломалось.
    /// </summary>
    public class AntiGodMethodTest
    {
        // ── (A) ПЛОХОЙ тест ────────────────────────────────────────
        // [Fact] public void Bad_AllCartOperations()
        // {
        //     var cart = new ShoppingCart();
        //     cart.AddItem(new CartItem("Apple", 1.5m, 2));  // add
        //     Assert.Single(cart.Items);                      // check count
        //     cart.AddItem(new CartItem("Bread", 2.0m, 1));
        //     Assert.Equal(5.0m, cart.GetTotal());           // check total
        //     cart.Clear();
        //     Assert.Empty(cart.Items);                       // check clear
        //     Assert.Equal(0m, cart.GetTotal());              // check total after clear
        //     // При падении — непонятно, на каком шаге!
        // }

        // ── (B) ХОРОШИЕ тесты — каждый проверяет одно ──────────────
        [Fact]
        public void Good_AddItem_IncreasesItemCount()
        {
            var cart = new FP8UnitTesting.Models.ShoppingCart();
            cart.AddItem(new FP8UnitTesting.Models.CartItem("Apple", 1.5m, 2));
            Assert.Single(cart.Items);
        }

        [Fact]
        public void Good_GetTotal_SumsAllItems()
        {
            var cart = new FP8UnitTesting.Models.ShoppingCart();
            cart.AddItem(new FP8UnitTesting.Models.CartItem("Apple", 1.5m, 2));
            cart.AddItem(new FP8UnitTesting.Models.CartItem("Bread", 2.0m, 1));
            Assert.Equal(5.0m, cart.GetTotal());
        }

        [Fact]
        public void Good_Clear_EmptiesCart()
        {
            var cart = new FP8UnitTesting.Models.ShoppingCart();
            cart.AddItem(new FP8UnitTesting.Models.CartItem("Apple", 1m, 1));
            cart.Clear();
            Assert.Empty(cart.Items);
        }
    }

    /// <summary>
    /// АНТИПАТТЕРН 3: "Тест со скрытой логикой" (Test with Hidden Logic)
    /// Тест сам содержит сложную логику (циклы, условия) — ошибка может быть в самом тесте.
    /// Правило: в тесте не должно быть if/for — только Arrange, Act, Assert.
    /// </summary>
    public class AntiHiddenLogicTest
    {
        // ── (A) ПЛОХОЙ тест ────────────────────────────────────────
        // [Fact] public void Bad_IsPrimeWithLoop()
        // {
        //     int[] primes = { 2, 3, 5, 7, 11 };
        //     foreach (var p in primes)
        //     {
        //         if (!MathUtils.IsPrime(p))          // условие в тесте!
        //             Assert.Fail($"{p} should be prime");
        //     }
        //     // Логика внутри теста — если ошибка в цикле, тест ложно-успешен.
        // }

        // ── (B) ХОРОШИЙ тест — xUnit [Theory] делает всё за нас ────
        [Theory]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(5)]
        [InlineData(7)]
        [InlineData(11)]
        public void Good_IsPrime_KnownPrimes_ReturnsTrue(int n)
        {
            // Никакой логики в теле — каждый InlineData = отдельный тест-кейс
            Assert.True(FP8UnitTesting.Models.MathUtils.IsPrime(n));
        }

        /// <summary>
        /// АНТИПАТТЕРН 4: "Тест без Assert" (Assertion-free Test)
        /// Тест не падает никогда — он ничего не проверяет.
        /// </summary>
        // ── (A) ПЛОХОЙ тест ────────────────────────────────────────
        // [Fact] public void Bad_NoAssert()
        // {
        //     var cart = new ShoppingCart();
        //     cart.AddItem(new CartItem("X", 1m, 1));
        //     decimal total = cart.GetTotal();
        //     // Забыли Assert.Equal(1m, total) — тест всегда зелёный, даже если total = 999
        // }

        // ── (B) ХОРОШИЙ тест ───────────────────────────────────────
        [Fact]
        public void Good_AlwaysHasAssert()
        {
            var cart = new FP8UnitTesting.Models.ShoppingCart();
            cart.AddItem(new FP8UnitTesting.Models.CartItem("X", 1m, 1));
            decimal total = cart.GetTotal();
            Assert.Equal(1m, total); // ← Assert обязателен!
        }
    }
}
