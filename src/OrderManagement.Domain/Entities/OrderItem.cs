using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Domain.Entities;

public sealed class OrderItem
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public string ProductName { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    private OrderItem() 
    {
        ProductName = string.Empty;
    }

    private OrderItem(Guid orderId, string productName, int quantity, decimal unitPrice)
    {
        Id = Guid.NewGuid();
        OrderId = orderId;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public static OrderItem Create(Guid orderId, string productName, int quantity, decimal unitPrice)
    {
        if (string.IsNullOrWhiteSpace(productName))
            throw new OrderValidationException("Product name cannot be empty.");

        if (quantity <= 0)
            throw new OrderValidationException("Quantity must be greater than zero.");

        if (unitPrice <= 0)
            throw new OrderValidationException("Unit price must be greater than zero.");

        return new OrderItem(orderId, productName, quantity, unitPrice);
    }

    public decimal GetTotalPrice() => UnitPrice * Quantity;
}
