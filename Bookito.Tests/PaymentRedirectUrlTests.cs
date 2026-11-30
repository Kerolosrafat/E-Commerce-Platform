using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Implementations;
using Bookito.DAL.Data;
using Bookito.DAL.Repositories;
using Bookito.Domain.Entities;
using Bookito.Domain.Enums;
using Xunit;

namespace Bookito.Tests;

public class PaymentRedirectUrlTests
{
    private ApplicationDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task CreateCheckoutSessionAsync_WithExistingQueryParams_ShouldAppendSessionIdWithAmpersand()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);

        var order = new Order
        {
            OrderId = 10,
            UserId = "user-123",
            OrderDate = DateTime.UtcNow,
            TotalPrice = 45.00m,
            OrderStatus = OrderStatus.Pending
        };
        await unitOfWork.Orders.AddAsync(order);
        await unitOfWork.SaveChangesAsync();

        var stripeOptions = Options.Create(new StripeSettings
        {
            PublishableKey = "pk_test_placeholder_bookito_pub_key",
            SecretKey = "sk_test_placeholder_bookito_sec_key",
            Currency = "gbp"
        });

        var paymentService = new PaymentService(
            unitOfWork,
            stripeOptions,
            NullLogger<PaymentService>.Instance);

        var orderDto = new OrderDto
        {
            OrderId = 10,
            UserId = "user-123",
            TotalPrice = 45.00m,
            Items = new List<OrderItemDto>()
        };

        var successUrl = "http://localhost:5000/Checkout/Success?orderId=10";
        var cancelUrl = "http://localhost:5000/Checkout/Cancel?orderId=10";

        // Act
        var result = await paymentService.CreateCheckoutSessionAsync(orderDto, successUrl, cancelUrl);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.SessionUrl);
        Assert.StartsWith("http://localhost:5000/Checkout/Success?orderId=10&session_id=mock_cs_", result.SessionUrl);
        Assert.DoesNotContain("??", result.SessionUrl);
        Assert.DoesNotContain("?orderId=10?session_id=", result.SessionUrl);

        // Verify order in database was updated with the mock session ID
        var updatedOrder = await unitOfWork.Orders.GetByIdAsync(10);
        Assert.NotNull(updatedOrder);
        Assert.Equal(result.SessionId, updatedOrder.StripeSessionId);
    }

    [Fact]
    public async Task CreateCheckoutSessionAsync_WithoutQueryParams_ShouldAppendSessionIdWithQuestionMark()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);

        var order = new Order
        {
            OrderId = 20,
            UserId = "user-456",
            OrderDate = DateTime.UtcNow,
            TotalPrice = 30.00m,
            OrderStatus = OrderStatus.Pending
        };
        await unitOfWork.Orders.AddAsync(order);
        await unitOfWork.SaveChangesAsync();

        var stripeOptions = Options.Create(new StripeSettings
        {
            PublishableKey = "pk_test_placeholder_bookito_pub_key",
            SecretKey = "sk_test_placeholder_bookito_sec_key",
            Currency = "gbp"
        });

        var paymentService = new PaymentService(
            unitOfWork,
            stripeOptions,
            NullLogger<PaymentService>.Instance);

        var orderDto = new OrderDto
        {
            OrderId = 20,
            UserId = "user-456",
            TotalPrice = 30.00m,
            Items = new List<OrderItemDto>()
        };

        var successUrl = "http://localhost:5000/Checkout/Success";
        var cancelUrl = "http://localhost:5000/Checkout/Cancel";

        // Act
        var result = await paymentService.CreateCheckoutSessionAsync(orderDto, successUrl, cancelUrl);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.SessionUrl);
        Assert.StartsWith("http://localhost:5000/Checkout/Success?session_id=mock_cs_", result.SessionUrl);
        Assert.DoesNotContain("&session_id=", result.SessionUrl);
    }
}
