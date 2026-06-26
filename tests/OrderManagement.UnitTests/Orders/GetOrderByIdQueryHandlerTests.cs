using FluentAssertions;
using Moq;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Application.Orders.Queries.GetOrderById;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Exceptions;
using Xunit;

namespace OrderManagement.UnitTests.Orders;

public sealed class GetOrderByIdQueryHandlerTests
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock;
    private readonly GetOrderByIdQueryHandler _handler;

    public GetOrderByIdQueryHandlerTests()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _handler = new GetOrderByIdQueryHandler(_orderRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingOrder_ReturnsOrderDetail()
    {
        var order = Order.Create(Guid.NewGuid());
        order.AddItem("Product A", 2, 10.00m);

        _orderRepositoryMock
            .Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var result = await _handler.Handle(new GetOrderByIdQuery(order.Id), CancellationToken.None);

        result.Should().NotBeNull();
        result.Id.Should().Be(order.Id);
        result.CustomerId.Should().Be(order.CustomerId);
        result.Status.Should().Be("Pending");
        result.TotalAmount.Should().Be(20.00m);
        result.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task Handle_NonExistentOrder_ThrowsOrderNotFoundException()
    {
        var orderId = Guid.NewGuid();
        _orderRepositoryMock
            .Setup(r => r.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var act = async () => await _handler.Handle(new GetOrderByIdQuery(orderId), CancellationToken.None);

        await act.Should().ThrowAsync<OrderNotFoundException>();
    }
}
