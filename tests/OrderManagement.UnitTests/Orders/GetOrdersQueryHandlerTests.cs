using FluentAssertions;
using Moq;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Application.Orders.Queries.GetOrders;
using OrderManagement.Domain.Entities;
using Xunit;

namespace OrderManagement.UnitTests.Orders;

public sealed class GetOrdersQueryHandlerTests
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock;
    private readonly GetOrdersQueryHandler _handler;

    public GetOrdersQueryHandlerTests()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _handler = new GetOrdersQueryHandler(_orderRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidPagination_ReturnsPagedOrders()
    {
        var order1 = CreateOrderWithItem();
        var order2 = CreateOrderWithItem();
        var orders = new List<Order> { order1, order2 }.AsReadOnly();

        _orderRepositoryMock
            .Setup(r => r.GetPagedAsync(1, 2, It.IsAny<CancellationToken>()))
            .ReturnsAsync((orders, 2));

        var result = await _handler.Handle(new GetOrdersQuery(1, 2), CancellationToken.None);

        result.Items.Should().HaveCount(2);
        result.Items.Select(i => i.Id).Should().ContainInOrder(order1.Id, order2.Id);
    }

    [Fact]
    public async Task Handle_ShouldReturnTotalCountAndPaginationMetadata()
    {
        var order = CreateOrderWithItem();
        var orders = new List<Order> { order }.AsReadOnly();

        _orderRepositoryMock
            .Setup(r => r.GetPagedAsync(2, 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync((orders, 11));

        var result = await _handler.Handle(new GetOrdersQuery(2, 5), CancellationToken.None);

        result.TotalCount.Should().Be(11);
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(5);
        result.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task Handle_WhenRepositoryReturnsEmptyList_ReturnsEmptyPagedResult()
    {
        _orderRepositoryMock
            .Setup(r => r.GetPagedAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Order>().AsReadOnly(), 0));

        var result = await _handler.Handle(new GetOrdersQuery(1, 10), CancellationToken.None);

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }

    [Fact]
    public async Task Handle_ShouldPreserveRepositoryOrder_MostRecentFirst()
    {
        var olderOrder = CreateOrderWithItem();
        var newerOrder = CreateOrderWithItem();

        var orderedFromRepository = new List<Order> { newerOrder, olderOrder }.AsReadOnly();

        _orderRepositoryMock
            .Setup(r => r.GetPagedAsync(1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((orderedFromRepository, 2));

        var result = await _handler.Handle(new GetOrdersQuery(1, 10), CancellationToken.None);

        result.Items.Should().HaveCount(2);
        result.Items[0].Id.Should().Be(newerOrder.Id);
        result.Items[1].Id.Should().Be(olderOrder.Id);
    }

    private static Order CreateOrderWithItem()
    {
        var order = Order.Create(Guid.NewGuid());
        order.AddItem("Product", 2, 10.00m);
        return order;
    }
}
