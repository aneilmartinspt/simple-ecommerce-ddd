using FluentAssertions;
using Moq;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Application.Orders.Commands.CreateOrder;
using OrderManagement.Domain.Entities;
using Xunit;

namespace OrderManagement.UnitTests.Orders;

public sealed class CreateOrderCommandHandlerTests
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CreateOrderCommandHandler _handler;

    public CreateOrderCommandHandlerTests()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new CreateOrderCommandHandler(_orderRepositoryMock.Object, _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesOrderAndReturnsResult()
    {
        var customerId = Guid.NewGuid();
        var command = new CreateOrderCommand(
            customerId,
            new List<CreateOrderItemDto>
            {
                new("Product A", 2, 10.00m),
                new("Product B", 1, 25.50m)
            });

        _orderRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.OrderId.Should().NotBeEmpty();
        result.TotalAmount.Should().Be(45.50m);
        result.ItemCount.Should().Be(2);

        _orderRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_EmptyItems_ThrowsException()
    {
        var command = new CreateOrderCommand(
            Guid.NewGuid(),
            new List<CreateOrderItemDto>());

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<Exception>();
    }

    [Fact]
    public async Task Handle_SingleItem_CalculatesTotalCorrectly()
    {
        var command = new CreateOrderCommand(
            Guid.NewGuid(),
            new List<CreateOrderItemDto>
            {
                new("Product X", 3, 15.00m)
            });

        _orderRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _unitOfWorkMock
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.TotalAmount.Should().Be(45.00m);
    }
}
