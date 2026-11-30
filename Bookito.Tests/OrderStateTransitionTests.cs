using Microsoft.EntityFrameworkCore;
using Bookito.BLL.Services.Implementations;
using Bookito.DAL.Data;
using Bookito.DAL.Repositories;
using Bookito.Domain.Entities;
using Bookito.Domain.Enums;
using Xunit;

namespace Bookito.Tests;

public class OrderStateTransitionTests
{
    private ApplicationDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);

        var product = new Product
        {
            ProductId = 10,
            ProductName = "The Secret History",
            Author = "Donna Tartt",
            Price = 28.00m,
            Quantity = 20,
            CategoryId = 1,
            BindingFormat = "Hardcover (Clothbound)",
            ISBN = "978-0-14-016777-1"
        };
        context.Products.Add(product);

        var order = new Order
        {
            OrderId = 100,
            UserId = "user-123",
            OrderDate = DateTime.UtcNow,
            TotalPrice = 56.00m,
            OrderStatus = OrderStatus.Pending,
            ShippingAddress = "24 George Street, Edinburgh, EH2 2PB, UK"
        };
        order.OrderDetails.Add(new OrderDetail
        {
            OrderDetailId = 1,
            OrderId = 100,
            ProductId = 10,
            Quantity = 2,
            UnitPrice = 28.00m,
            Status = "Pending"
        });
        context.Orders.Add(order);

        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task Order_StateTransition_FromPendingToPaidProcessing_ShouldSucceed()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var orderService = new OrderService(unitOfWork);

        // Act
        var result = await orderService.UpdateOrderStatusAsync(100, OrderStatus.PaidProcessing);

        // Assert
        Assert.True(result);
        var updated = await unitOfWork.Orders.GetByIdAsync(100);
        Assert.Equal(OrderStatus.PaidProcessing, updated?.OrderStatus);
    }

    [Fact]
    public async Task Order_StateTransition_FromDeliveredToPending_ShouldThrowInvalidOperationException()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var orderService = new OrderService(unitOfWork);

        // Move to Delivered
        await orderService.UpdateOrderStatusAsync(100, OrderStatus.PaidProcessing);
        await orderService.UpdateOrderStatusAsync(100, OrderStatus.Shipped);
        await orderService.UpdateOrderStatusAsync(100, OrderStatus.Delivered);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            orderService.UpdateOrderStatusAsync(100, OrderStatus.Pending)
        );
    }

    [Fact]
    public async Task Order_Cancellation_WhenPaidProcessing_ShouldRestockInventory()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var orderService = new OrderService(unitOfWork);

        // Move to PaidProcessing and deduct stock
        await orderService.UpdateOrderStatusAsync(100, OrderStatus.PaidProcessing);
        var product = await unitOfWork.Products.GetByIdAsync(10);
        product!.Quantity -= 2; // Simulated deduction upon payment (20 - 2 = 18)
        await unitOfWork.SaveChangesAsync();

        // Act (Cancel order)
        var cancelled = await orderService.CancelOrderAsync(100, "user-123");

        // Assert
        Assert.True(cancelled);
        var updatedProduct = await unitOfWork.Products.GetByIdAsync(10);
        // Stock should be replenished by 2 back to 20
        Assert.Equal(20, updatedProduct?.Quantity);

        var order = await unitOfWork.Orders.GetByIdAsync(100);
        Assert.Equal(OrderStatus.Cancelled, order?.OrderStatus);
    }
}
