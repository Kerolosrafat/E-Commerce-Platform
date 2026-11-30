using Bookito.BLL.DTOs;
using Xunit;

namespace Bookito.Tests;

public class CartCalculationTests
{
    [Fact]
    public void Cart_LineTotal_ShouldBe_UnitPriceMultipliedByQuantity()
    {
        // Arrange
        var item = new CartItemDto
        {
            ProductId = 1,
            ProductName = "The Secret History",
            Author = "Donna Tartt",
            UnitPrice = 28.00m,
            Quantity = 2
        };

        // Act & Assert
        Assert.Equal(56.00m, item.LineTotal);
    }

    [Fact]
    public void Cart_Subtotal_ShouldSumAllLineTotals()
    {
        // Arrange
        var cart = new CartSummaryDto
        {
            Items = new List<CartItemDto>
            {
                new() { ProductId = 1, UnitPrice = 28.00m, Quantity = 1 },
                new() { ProductId = 2, UnitPrice = 26.00m, Quantity = 2 }
            }
        };

        // Act & Assert (28 + 52 = 80)
        Assert.Equal(80.00m, cart.Subtotal);
        Assert.Equal(3, cart.TotalQuantity);
    }

    [Fact]
    public void Cart_TaxAmount_ShouldBe_EightPercentOfSubtotal()
    {
        // Arrange
        var cart = new CartSummaryDto
        {
            Items = new List<CartItemDto>
            {
                new() { ProductId = 1, UnitPrice = 100m, Quantity = 1 }
            }
        };

        // Act & Assert (8% of £100 = £8.00)
        Assert.Equal(8.00m, cart.TaxAmount);
    }

    [Fact]
    public void Cart_ShippingFee_ShouldBe_Zero_When_SubtotalExceedsThreshold()
    {
        // Arrange (Subtotal >= £40)
        var cart = new CartSummaryDto
        {
            Items = new List<CartItemDto>
            {
                new() { ProductId = 1, UnitPrice = 50m, Quantity = 1 }
            }
        };

        // Act & Assert
        Assert.Equal(0.00m, cart.ShippingFee);
    }

    [Fact]
    public void Cart_ShippingFee_ShouldBe_StandardCourierRate_When_SubtotalIsBelowThreshold()
    {
        // Arrange (Subtotal < £40, e.g. £28.00)
        var cart = new CartSummaryDto
        {
            Items = new List<CartItemDto>
            {
                new() { ProductId = 1, UnitPrice = 28.00m, Quantity = 1 }
            }
        };

        // Act & Assert (Bookito courier fee is £4.50)
        Assert.Equal(4.50m, cart.ShippingFee);
    }

    [Fact]
    public void Cart_GrandTotal_ShouldBe_SumOfSubtotal_Tax_And_Shipping_Minus_Discount()
    {
        // Arrange (Subtotal = £28.00, Tax = 8% = £2.24, Shipping = £4.50, Discount = £0.00)
        var cart = new CartSummaryDto
        {
            Items = new List<CartItemDto>
            {
                new() { ProductId = 1, UnitPrice = 28.00m, Quantity = 1 }
            }
        };

        // Act & Assert: £28.00 + £2.24 + £4.50 = £34.74
        Assert.Equal(34.74m, cart.GrandTotal);
    }

    [Fact]
    public void Cart_Should_Include_ComplimentaryBookmark()
    {
        var cart = new CartSummaryDto();
        Assert.True(cart.ComplimentaryBookmark);
    }
}
