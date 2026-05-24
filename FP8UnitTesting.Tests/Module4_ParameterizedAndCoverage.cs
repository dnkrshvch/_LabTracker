using FP8UnitTesting.Models;
using Xunit;

namespace FP8UnitTesting.Tests
{
    // ══════════════════════════════════════════════════════════════════
    // МОДУЛЬ 4 — Параметризованные тесты и покрытие кода
    // ══════════════════════════════════════════════════════════════════

    // ── Задание 4.1 ── IsPrime — параметризованный тест ───────────
    public class MathUtilsTests
    {
        // Один параметризованный тест покрывает все случаи сразу
        [Theory]
        // Простые числа
        [InlineData(2,   true)]
        [InlineData(3,   true)]
        [InlineData(5,   true)]
        [InlineData(7,   true)]
        [InlineData(11,  true)]
        [InlineData(13,  true)]
        [InlineData(17,  true)]
        [InlineData(19,  true)]
        [InlineData(97,  true)]
        // Не простые
        [InlineData(1,   false)]
        [InlineData(4,   false)]
        [InlineData(6,   false)]
        [InlineData(9,   false)]
        [InlineData(15,  false)]
        [InlineData(100, false)]
        // Отрицательные и ноль
        [InlineData(0,   false)]
        [InlineData(-1,  false)]
        [InlineData(-7,  false)]
        [InlineData(-100,false)]
        public void IsPrime_VariousInputs_ReturnsExpected(int n, bool expected)
        {
            // Act
            bool result = MathUtils.IsPrime(n);

            // Assert
            Assert.Equal(expected, result);
        }
    }

    // ── Задание 4.2 ── Coverage analysis — CartItem + ShoppingCart ─
    /// <summary>
    /// Тесты написаны для выявления НЕПОКРЫТЫХ ветвей.
    /// После запуска coverlet выявляет строки, не охваченные выше;
    /// эти тесты "добивают" покрытие до ~100%.
    /// </summary>
    public class CoverageCompletionTests
    {
        // CartItem.Subtotal — уже покрыто, но явный тест документирует ветвь
        [Fact]
        public void CartItem_Subtotal_IsProductOfPriceAndQuantity()
        {
            var item = new CartItem("Widget", 5.00m, 4);
            Assert.Equal(20.00m, item.Subtotal);
        }

        // Ветвь: CartItem с пробельным именем бросает ArgumentException
        [Fact]
        public void CartItem_WhitespaceName_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new CartItem("   ", 1m, 1));
        }

        // Ветвь: CartItem с отрицательной ценой бросает ArgumentOutOfRangeException
        [Fact]
        public void CartItem_NegativePrice_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CartItem("X", -1m, 1));
        }

        // Ветвь: GetTotal при нескольких товарах с qty > 1
        [Fact]
        public void ShoppingCart_MultipleItemsWithMultipleQty_TotalIsCorrect()
        {
            var cart = new ShoppingCart();
            cart.AddItem(new CartItem("A", 10m, 3)); // 30
            cart.AddItem(new CartItem("B", 5m, 2));  // 10
            Assert.Equal(40m, cart.GetTotal());
        }

        // Ветвь: DiscountCalculator — boundary 99.99 (ниже порога)
        [Fact]
        public void DiscountCalculator_JustBelowThreshold_ReturnsZero()
        {
            decimal discount = DiscountCalculator.CalculateDiscount(99.99m, false);
            Assert.Equal(0m, discount);
        }

        // EmailValidator — ветвь: есть '@', нет '.' в домене
        [Fact]
        public void EmailValidator_DomainWithoutDot_ReturnsFalse()
        {
            Assert.False(EmailValidator.IsValid("user@localhost"));
        }

        // EmailValidator — ветвь: пустой локальный адрес
        [Fact]
        public void EmailValidator_EmptyLocalPart_ReturnsFalse()
        {
            Assert.False(EmailValidator.IsValid("@domain.com"));
        }

        // GradeCalculator — ветвь: верхняя граница каждой категории
        [Theory]
        [InlineData(50, "F")]
        [InlineData(65, "D")]
        [InlineData(75, "C")]
        [InlineData(85, "B")]
        [InlineData(95, "A")]
        public void GradeCalculator_MidRangeScores_ReturnCorrectGrade(int score, string expected)
        {
            Assert.Equal(expected, GradeCalculator.GetGrade(score));
        }
    }
}
