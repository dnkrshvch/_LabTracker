using FP8UnitTesting.Models;
using Xunit;

namespace FP8UnitTesting.Tests
{
    // ══════════════════════════════════════════════════════════════════
    // МОДУЛЬ 1 — Базовые тесты и паттерн AAA (Arrange, Act, Assert)
    // ══════════════════════════════════════════════════════════════════

    // ── Задание 1.1 ── DiscountCalculator ─────────────────────────
    public class DiscountCalculatorTests
    {
        [Fact]
        public void CalculateDiscount_NonMemberBelowThreshold_ReturnsZero()
        {
            // Arrange
            decimal orderTotal = 50m;
            bool isMember = false;

            // Act
            decimal discount = DiscountCalculator.CalculateDiscount(orderTotal, isMember);

            // Assert
            Assert.Equal(0m, discount);
        }

        [Fact]
        public void CalculateDiscount_NonMemberAboveThreshold_ReturnsTenPercent()
        {
            // Arrange
            decimal orderTotal = 200m;
            bool isMember = false;

            // Act
            decimal discount = DiscountCalculator.CalculateDiscount(orderTotal, isMember);

            // Assert
            Assert.Equal(20m, discount); // 200 * 0.10
        }

        [Fact]
        public void CalculateDiscount_Member_ReturnsFifteenPercent()
        {
            // Arrange
            decimal orderTotal = 100m;
            bool isMember = true;

            // Act
            decimal discount = DiscountCalculator.CalculateDiscount(orderTotal, isMember);

            // Assert
            Assert.Equal(15m, discount); // 100 * 0.15
        }

        [Fact]
        public void CalculateDiscount_MemberWithSmallOrder_StillGetsMemberDiscount()
        {
            // Arrange — member discount overrides the threshold rule
            decimal orderTotal = 30m;
            bool isMember = true;

            // Act
            decimal discount = DiscountCalculator.CalculateDiscount(orderTotal, isMember);

            // Assert
            Assert.Equal(4.5m, discount);
        }

        [Fact]
        public void CalculateDiscount_NegativeTotal_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            decimal orderTotal = -10m;

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(
                () => DiscountCalculator.CalculateDiscount(orderTotal, false));
        }

        [Fact]
        public void CalculateDiscount_ZeroTotal_ReturnsZero()
        {
            // Arrange
            decimal orderTotal = 0m;

            // Act
            decimal discount = DiscountCalculator.CalculateDiscount(orderTotal, false);

            // Assert
            Assert.Equal(0m, discount);
        }

        [Fact]
        public void CalculateDiscount_ExactlyAtThreshold_ReturnsTenPercent()
        {
            // Arrange — boundary: exactly 100
            decimal orderTotal = 100m;
            bool isMember = false;

            // Act
            decimal discount = DiscountCalculator.CalculateDiscount(orderTotal, isMember);

            // Assert
            Assert.Equal(10m, discount);
        }
    }

    // ── Задание 1.2 ── ShoppingCart ───────────────────────────────
    public class ShoppingCartTests
    {
        [Fact]
        public void AddItem_SingleItem_CartContainsItem()
        {
            // Arrange
            var cart = new ShoppingCart();
            var item = new CartItem("Apple", 1.50m, 3);

            // Act
            cart.AddItem(item);

            // Assert
            Assert.Single(cart.Items);
            Assert.Contains(item, cart.Items);
        }

        [Fact]
        public void GetTotal_MultipleItems_ReturnsSumOfSubtotals()
        {
            // Arrange
            var cart = new ShoppingCart();
            cart.AddItem(new CartItem("Apple", 1.50m, 2));   // 3.00
            cart.AddItem(new CartItem("Bread", 2.00m, 1));   // 2.00

            // Act
            decimal total = cart.GetTotal();

            // Assert
            Assert.Equal(5.00m, total);
        }

        [Fact]
        public void Clear_AfterAddingItems_CartIsEmpty()
        {
            // Arrange
            var cart = new ShoppingCart();
            cart.AddItem(new CartItem("Apple", 1m, 1));
            cart.AddItem(new CartItem("Milk", 2m, 2));

            // Act
            cart.Clear();

            // Assert
            Assert.Empty(cart.Items);
            Assert.Equal(0m, cart.GetTotal());
        }

        [Fact]
        public void GetTotal_EmptyCart_ReturnsZero()
        {
            // Arrange
            var cart = new ShoppingCart();

            // Act
            decimal total = cart.GetTotal();

            // Assert
            Assert.Equal(0m, total);
        }

        [Fact]
        public void AddItem_NullItem_ThrowsArgumentNullException()
        {
            // Arrange
            var cart = new ShoppingCart();

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => cart.AddItem(null!));
        }

        [Fact]
        public void CartItem_NegativeQuantity_ThrowsArgumentOutOfRangeException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new CartItem("Apple", 1m, 0));
        }
    }

    // ── Задание 1.3 ── EmailValidator ─────────────────────────────
    public class EmailValidatorTests
    {
        [Theory]
        [InlineData("user@example.com")]
        [InlineData("name.surname@domain.org")]
        [InlineData("test+tag@mail.co.uk")]
        public void IsValid_CorrectEmail_ReturnsTrue(string email)
        {
            // Act
            bool result = EmailValidator.IsValid(email);
            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsValid_MissingAtSign_ReturnsFalse()
        {
            // Arrange
            string email = "invalidemail.com";
            // Act & Assert
            Assert.False(EmailValidator.IsValid(email));
        }

        [Fact]
        public void IsValid_TwoAtSigns_ReturnsFalse()
        {
            // Arrange
            string email = "user@@domain.com";
            // Act & Assert
            Assert.False(EmailValidator.IsValid(email));
        }

        [Fact]
        public void IsValid_EmptyString_ReturnsFalse()
        {
            Assert.False(EmailValidator.IsValid(string.Empty));
        }

        [Fact]
        public void IsValid_NullInput_ReturnsFalse()
        {
            Assert.False(EmailValidator.IsValid(null));
        }

        [Fact]
        public void IsValid_NoDotInDomain_ReturnsFalse()
        {
            Assert.False(EmailValidator.IsValid("user@nodotdomain"));
        }

        [Fact]
        public void IsValid_WhitespaceOnly_ReturnsFalse()
        {
            Assert.False(EmailValidator.IsValid("   "));
        }
    }
}
