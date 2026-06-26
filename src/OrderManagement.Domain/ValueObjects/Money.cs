using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Domain.ValueObjects;

public sealed class Money : IEquatable<Money>
{
    public decimal Amount { get; }

    private Money(decimal amount)
    {
        Amount = amount;
    }

    public static Money Of(decimal amount)
    {
        if (amount <= 0)
            throw new OrderValidationException("Money amount must be greater than zero.");
        return new Money(amount);
    }

    public static Money Zero() => new(0m);

    public Money Add(Money other) => new(Amount + other.Amount);

    public Money Multiply(int factor) => new(Amount * factor);

    public bool Equals(Money? other)
    {
        if (other is null) return false;
        return Amount == other.Amount;
    }

    public override bool Equals(object? obj) => obj is Money money && Equals(money);

    public override int GetHashCode() => Amount.GetHashCode();

    public static bool operator ==(Money left, Money right) => left.Equals(right);

    public static bool operator !=(Money left, Money right) => !left.Equals(right);

    public override string ToString() => Amount.ToString("F2");
}
