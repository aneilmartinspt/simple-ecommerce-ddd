namespace OrderManagement.Domain.Exceptions;

public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}

public sealed class OrderNotFoundException : DomainException
{
    public OrderNotFoundException(Guid id) : base($"Order with id '{id}' was not found.") { }
}

public sealed class InvalidOrderOperationException : DomainException
{
    public InvalidOrderOperationException(string message) : base(message) { }
}

public sealed class OrderValidationException : DomainException
{
    public OrderValidationException(string message) : base(message) { }
}
