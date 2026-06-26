using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Domain.Entities;

public sealed class Order
{
    private readonly List<OrderItem> _items = [];

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public decimal TotalAmount { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    private Order(Guid customerId)
    {
        Id = Guid.NewGuid();
        CustomerId = customerId;
        Status = OrderStatus.Pending;
        CreatedAt = DateTime.UtcNow;
        TotalAmount = 0m;
    }

    public static Order Create(Guid customerId)
    {
        if (customerId == Guid.Empty)
            throw new OrderValidationException("CustomerId cannot be empty.");

        return new Order(customerId);
    }

    public void AddItem(string productName, int quantity, decimal unitPrice)
    {
        var item = OrderItem.Create(Id, productName, quantity, unitPrice);
        _items.Add(item);
        RecalculateTotalAmount();
    }

    public void Cancel()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOrderOperationException(
                $"Only orders with status '{OrderStatus.Pending}' can be cancelled. Current status: '{Status}'.");

        Status = OrderStatus.Cancelled;
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOrderOperationException(
                $"Only orders with status '{OrderStatus.Pending}' can be confirmed. Current status: '{Status}'.");

        if (_items.Count == 0)
            throw new InvalidOrderOperationException("Order must have at least one item.");

        Status = OrderStatus.Confirmed;
    }

    public void EnsureHasItems()
    {
        if (_items.Count == 0)
            throw new OrderValidationException("An order must have at least one item.");
    }

    private void RecalculateTotalAmount()
    {
        TotalAmount = _items.Sum(i => i.GetTotalPrice());
    }
}
