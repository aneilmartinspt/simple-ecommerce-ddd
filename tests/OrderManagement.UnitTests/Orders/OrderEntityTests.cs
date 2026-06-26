using FluentAssertions;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;
using Xunit;

namespace OrderManagement.UnitTests.Orders;

public sealed class OrderEntityTests
{
    [Fact]
    public void Create_ValidCustomerId_CreatesOrderWithPendingStatus()
    {
        var customerId = Guid.NewGuid();

        var order = Order.Create(customerId);

        order.Should().NotBeNull();
        order.Id.Should().NotBeEmpty();
        order.CustomerId.Should().Be(customerId);
        order.Status.Should().Be(OrderStatus.Pending);
        order.TotalAmount.Should().Be(0m);
        order.Items.Should().BeEmpty();
    }

    [Fact]
    public void Create_EmptyCustomerId_ThrowsOrderValidationException()
    {
        var act = () => Order.Create(Guid.Empty);

        act.Should().Throw<OrderValidationException>();
    }

    [Fact]
    public void AddItem_ValidItem_AddsItemAndRecalculatesTotal()
    {
        var order = Order.Create(Guid.NewGuid());

        order.AddItem("Product A", 2, 15.00m);

        order.Items.Should().HaveCount(1);
        order.TotalAmount.Should().Be(30.00m);
    }

    [Fact]
    public void AddItem_MultipleItems_CalculatesTotalCorrectly()
    {
        var order = Order.Create(Guid.NewGuid());

        order.AddItem("Product A", 2, 10.00m);
        order.AddItem("Product B", 3, 5.00m);

        order.TotalAmount.Should().Be(35.00m);
    }

    [Fact]
    public void AddItem_ZeroQuantity_ThrowsOrderValidationException()
    {
        var order = Order.Create(Guid.NewGuid());

        var act = () => order.AddItem("Product A", 0, 10.00m);

        act.Should().Throw<OrderValidationException>();
    }

    [Fact]
    public void AddItem_ZeroUnitPrice_ThrowsOrderValidationException()
    {
        var order = Order.Create(Guid.NewGuid());

        var act = () => order.AddItem("Product A", 1, 0m);

        act.Should().Throw<OrderValidationException>();
    }

    [Fact]
    public void Cancel_PendingOrder_ChangesStatusToCancelled()
    {
        var order = Order.Create(Guid.NewGuid());
        order.AddItem("Product A", 1, 10.00m);

        order.Cancel();

        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void Cancel_AlreadyCancelledOrder_ThrowsInvalidOrderOperationException()
    {
        var order = Order.Create(Guid.NewGuid());
        order.AddItem("Product A", 1, 10.00m);
        order.Cancel();

        var act = () => order.Cancel();

        act.Should().Throw<InvalidOrderOperationException>();
    }

    [Fact]
    public void EnsureHasItems_EmptyOrder_ThrowsOrderValidationException()
    {
        var order = Order.Create(Guid.NewGuid());

        var act = () => order.EnsureHasItems();

        act.Should().Throw<OrderValidationException>();
    }

    [Fact]
    public void EnsureHasItems_OrderWithItems_DoesNotThrow()
    {
        var order = Order.Create(Guid.NewGuid());
        order.AddItem("Product A", 1, 10.00m);

        var act = () => order.EnsureHasItems();

        act.Should().NotThrow();
    }
}
