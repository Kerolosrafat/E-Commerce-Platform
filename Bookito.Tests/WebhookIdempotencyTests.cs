using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Bookito.BLL.DTOs;
using Bookito.BLL.Services.Implementations;
using Bookito.DAL.Data;
using Bookito.DAL.Repositories;
using Bookito.Domain.Entities;
using Xunit;

namespace Bookito.Tests;

public class WebhookIdempotencyTests
{
    private ApplicationDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task Webhook_DuplicateEvent_ShouldBeHandledIdempotently()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        using var unitOfWork = new UnitOfWork(context);

        var stripeOptions = Options.Create(new StripeSettings
        {
            PublishableKey = "pk_test_123",
            SecretKey = "sk_test_123",
            WebhookSecret = "" // empty to test event parsing directly
        });

        var paymentService = new PaymentService(
            unitOfWork,
            stripeOptions,
            NullLogger<PaymentService>.Instance);

        // Pre-seed an already processed event ID
        var existingEventId = "evt_test_already_processed_123";
        await unitOfWork.WebhookEvents.AddAsync(new WebhookEventRecord
        {
            EventId = existingEventId,
            EventType = "checkout.session.completed",
            ProcessedAt = DateTime.UtcNow
        });
        await unitOfWork.SaveChangesAsync();

        var jsonPayload = $@"{{
            ""id"": ""{existingEventId}"",
            ""object"": ""event"",
            ""type"": ""checkout.session.completed"",
            ""data"": {{
                ""object"": {{
                    ""id"": ""cs_test_999""
                }}
            }}
        }}";

        // Act
        var result = await paymentService.ProcessWebhookAsync(jsonPayload, "dummy_sig");

        // Assert
        Assert.True(result.Success, $"Expected Success true, but got false. Message: {result.Message}");
        Assert.Contains("Idempotent replay", result.Message);
    }
}
