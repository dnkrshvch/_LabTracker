using Moq;
using FP8UnitTesting.Models;
using FP8UnitTesting.Services;
using Xunit;

namespace FP8UnitTesting.Tests
{
    // ══════════════════════════════════════════════════════════════════
    // МОДУЛЬ 3 — Изоляция зависимостей (Stubs, Mocks, Fakes)
    // ══════════════════════════════════════════════════════════════════

    // ── Задание 3.1 ── PaymentProcessor + stub IPaymentGateway ────
    public class PaymentProcessorTests
    {
        [Fact]
        public void ProcessPayment_GatewayApproves_ReturnsSuccessResult()
        {
            // Arrange
            var gatewayStub = new Mock<IPaymentGateway>();
            gatewayStub
                .Setup(g => g.Charge(It.IsAny<string>(), It.IsAny<decimal>()))
                .Returns(true);  // stub: always approve

            var processor = new PaymentProcessor(gatewayStub.Object);

            // Act
            var result = processor.ProcessPayment("4111111111111111", 99.99m);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Payment successful.", result.Message);
        }

        [Fact]
        public void ProcessPayment_GatewayDeclines_ReturnsFailureResult()
        {
            // Arrange
            var gatewayStub = new Mock<IPaymentGateway>();
            gatewayStub
                .Setup(g => g.Charge(It.IsAny<string>(), It.IsAny<decimal>()))
                .Returns(false); // stub: always decline

            var processor = new PaymentProcessor(gatewayStub.Object);

            // Act
            var result = processor.ProcessPayment("4111111111111111", 50m);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("declined", result.Message);
        }

        [Fact]
        public void ProcessPayment_EmptyCardNumber_ReturnsFailureWithoutCallingGateway()
        {
            // Arrange
            var gatewayMock = new Mock<IPaymentGateway>();
            var processor = new PaymentProcessor(gatewayMock.Object);

            // Act
            var result = processor.ProcessPayment("", 50m);

            // Assert
            Assert.False(result.Success);
            // Verify gateway was NEVER called — invalid input should not reach the real gateway
            gatewayMock.Verify(g => g.Charge(It.IsAny<string>(), It.IsAny<decimal>()), Times.Never);
        }

        [Fact]
        public void ProcessPayment_ZeroAmount_ReturnsFailureWithoutCallingGateway()
        {
            // Arrange
            var gatewayMock = new Mock<IPaymentGateway>();
            var processor = new PaymentProcessor(gatewayMock.Object);

            // Act
            var result = processor.ProcessPayment("4111111111111111", 0m);

            // Assert
            Assert.False(result.Success);
            gatewayMock.Verify(g => g.Charge(It.IsAny<string>(), It.IsAny<decimal>()), Times.Never);
        }
    }

    // ── Задание 3.2 ── OrderService + mock INotificationService ───
    public class OrderServiceTests
    {
        [Fact]
        public void PlaceOrder_ValidOrder_CallsSendConfirmationWithCorrectArguments()
        {
            // Arrange
            var notificationMock = new Mock<INotificationService>();
            var orderService = new OrderService(notificationMock.Object);

            string customerEmail = "alice@example.com";
            string orderId = "ORD-001";

            // Act
            orderService.PlaceOrder(customerEmail, orderId);

            // Assert — verify that SendConfirmation was called exactly once
            // with the EXACT expected arguments
            notificationMock.Verify(
                n => n.SendConfirmation(customerEmail, orderId),
                Times.Once,
                "SendConfirmation should be called once with the correct email and orderId.");
        }

        [Fact]
        public void PlaceOrder_ValidOrder_SendsConfirmationExactlyOnce()
        {
            // Arrange
            var notificationMock = new Mock<INotificationService>();
            var orderService = new OrderService(notificationMock.Object);

            // Act
            orderService.PlaceOrder("bob@example.com", "ORD-002");

            // Assert — no more, no less than one call
            notificationMock.Verify(
                n => n.SendConfirmation(It.IsAny<string>(), It.IsAny<string>()),
                Times.Once);
        }

        [Fact]
        public void PlaceOrder_EmptyEmail_ThrowsArgumentException_NeverCallsNotification()
        {
            // Arrange
            var notificationMock = new Mock<INotificationService>();
            var orderService = new OrderService(notificationMock.Object);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => orderService.PlaceOrder("", "ORD-003"));

            // Verify notification was NOT sent on validation failure
            notificationMock.Verify(
                n => n.SendConfirmation(It.IsAny<string>(), It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public void PlaceOrder_EmptyOrderId_ThrowsArgumentException()
        {
            var notificationMock = new Mock<INotificationService>();
            var orderService = new OrderService(notificationMock.Object);

            Assert.Throws<ArgumentException>(
                () => orderService.PlaceOrder("alice@example.com", ""));
        }
    }

    // ── Задание 3.3 ── FakeUserRepository ─────────────────────────
    public class UserServiceFakeRepositoryTests
    {
        private static UserService CreateService(out FakeUserRepository repo)
        {
            repo = new FakeUserRepository();
            return new UserService(repo);
        }

        [Fact]
        public void RegisterUser_NewUser_UserIsStoredInRepository()
        {
            // Arrange
            var service = CreateService(out var fakeRepo);
            var user = new User { Id = 1, Username = "alice", Email = "alice@example.com" };

            // Act
            service.RegisterUser(user);

            // Assert — query the fake repo directly
            var found = fakeRepo.FindByUsername("alice");
            Assert.NotNull(found);
            Assert.Equal("alice@example.com", found.Email);
        }

        [Fact]
        public void RegisterUser_DuplicateUsername_ThrowsInvalidOperationException()
        {
            // Arrange
            var service = CreateService(out _);
            service.RegisterUser(new User { Id = 1, Username = "alice", Email = "a@a.com" });

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                service.RegisterUser(new User { Id = 2, Username = "alice", Email = "b@b.com" }));
        }

        [Fact]
        public void GetUser_ExistingId_ReturnsCorrectUser()
        {
            // Arrange
            var service = CreateService(out _);
            service.RegisterUser(new User { Id = 42, Username = "bob", Email = "bob@example.com" });

            // Act
            var user = service.GetUser(42);

            // Assert
            Assert.Equal("bob", user.Username);
        }

        [Fact]
        public void GetUser_NonExistingId_ThrowsKeyNotFoundException()
        {
            var service = CreateService(out _);
            Assert.Throws<KeyNotFoundException>(() => service.GetUser(999));
        }

        [Fact]
        public void RegisterUser_EmptyUsername_ThrowsArgumentException()
        {
            var service = CreateService(out _);
            Assert.Throws<ArgumentException>(() =>
                service.RegisterUser(new User { Id = 1, Username = "", Email = "x@x.com" }));
        }

        [Fact]
        public void FakeRepository_GetAll_ReturnsAllAddedUsers()
        {
            // Arrange
            var repo = new FakeUserRepository();
            repo.Add(new User { Id = 1, Username = "a", Email = "a@a.com" });
            repo.Add(new User { Id = 2, Username = "b", Email = "b@b.com" });

            // Act
            var all = repo.GetAll().ToList();

            // Assert
            Assert.Equal(2, all.Count);
        }
    }
}
