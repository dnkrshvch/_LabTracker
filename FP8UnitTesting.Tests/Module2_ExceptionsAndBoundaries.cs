using FP8UnitTesting.Models;
using Xunit;

namespace FP8UnitTesting.Tests
{
    // ══════════════════════════════════════════════════════════════════
    // МОДУЛЬ 2 — Тестирование исключений и граничных условий
    // ══════════════════════════════════════════════════════════════════

    // ── Задание 2.1 ── BankAccount ────────────────────────────────
    public class BankAccountTests
    {
        [Fact]
        public void Withdraw_AmountExceedsBalance_ThrowsInsufficientFundsException()
        {
            // Arrange
            var account = new BankAccount(100m);

            // Act & Assert
            var ex = Assert.Throws<InsufficientFundsException>(() => account.Withdraw(150m));

            // Verify exception carries correct data
            Assert.Equal(150m, ex.Requested);
            Assert.Equal(100m, ex.Available);
        }

        [Fact]
        public void Withdraw_ExactBalance_ReducesBalanceToZero()
        {
            // Arrange
            var account = new BankAccount(100m);

            // Act
            account.Withdraw(100m);

            // Assert
            Assert.Equal(0m, account.Balance);
        }

        [Fact]
        public void Withdraw_ValidAmount_DeductsFromBalance()
        {
            // Arrange
            var account = new BankAccount(500m);

            // Act
            account.Withdraw(200m);

            // Assert
            Assert.Equal(300m, account.Balance);
        }

        [Fact]
        public void Deposit_ValidAmount_IncreasesBalance()
        {
            // Arrange
            var account = new BankAccount(100m);

            // Act
            account.Deposit(50m);

            // Assert
            Assert.Equal(150m, account.Balance);
        }

        [Fact]
        public void Withdraw_ZeroAmount_ThrowsArgumentOutOfRangeException()
        {
            var account = new BankAccount(100m);
            Assert.Throws<ArgumentOutOfRangeException>(() => account.Withdraw(0m));
        }

        [Fact]
        public void Withdraw_NegativeAmount_ThrowsArgumentOutOfRangeException()
        {
            var account = new BankAccount(100m);
            Assert.Throws<ArgumentOutOfRangeException>(() => account.Withdraw(-10m));
        }

        [Fact]
        public void Constructor_NegativeBalance_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new BankAccount(-1m));
        }

        [Fact]
        public void InsufficientFundsException_MessageContainsAmounts()
        {
            // Arrange
            var account = new BankAccount(50m);

            // Act
            var ex = Record.Exception(() => account.Withdraw(200m));

            // Assert
            Assert.IsType<InsufficientFundsException>(ex);
            Assert.Contains("200", ex.Message);
            Assert.Contains("50", ex.Message);
        }
    }

    // ── Задание 2.2 ── GradeCalculator boundary values ────────────
    public class GradeCalculatorTests
    {
        // ── A boundary ──
        [Fact] public void GetGrade_90_ReturnsA() => Assert.Equal("A", GradeCalculator.GetGrade(90));
        [Fact] public void GetGrade_100_ReturnsA() => Assert.Equal("A", GradeCalculator.GetGrade(100));
        [Fact] public void GetGrade_89_ReturnsB() => Assert.Equal("B", GradeCalculator.GetGrade(89));

        // ── B boundary ──
        [Fact] public void GetGrade_80_ReturnsB() => Assert.Equal("B", GradeCalculator.GetGrade(80));
        [Fact] public void GetGrade_79_ReturnsC() => Assert.Equal("C", GradeCalculator.GetGrade(79));

        // ── C boundary ──
        [Fact] public void GetGrade_70_ReturnsC() => Assert.Equal("C", GradeCalculator.GetGrade(70));
        [Fact] public void GetGrade_69_ReturnsD() => Assert.Equal("D", GradeCalculator.GetGrade(69));

        // ── D boundary ──
        [Fact] public void GetGrade_60_ReturnsD() => Assert.Equal("D", GradeCalculator.GetGrade(60));
        [Fact] public void GetGrade_59_ReturnsF() => Assert.Equal("F", GradeCalculator.GetGrade(59));

        // ── F ──
        [Fact] public void GetGrade_0_ReturnsF() => Assert.Equal("F", GradeCalculator.GetGrade(0));

        // ── Out of range ──
        [Fact]
        public void GetGrade_NegativeScore_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => GradeCalculator.GetGrade(-1));
        }

        [Fact]
        public void GetGrade_ScoreOver100_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => GradeCalculator.GetGrade(101));
        }
    }
}
