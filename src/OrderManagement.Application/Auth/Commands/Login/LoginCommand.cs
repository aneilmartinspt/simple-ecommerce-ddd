using FluentValidation;
using MediatR;
using OrderManagement.Application.Common.Interfaces;

namespace OrderManagement.Application.Auth.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<LoginResult>;

public sealed record LoginResult(string Token, string Email);

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResult>
{
    private const string FixedEmail = "dev@martech.com";
    private const string FixedPassword = "Senha@123";

    private readonly IJwtTokenService _jwtTokenService;

    public LoginCommandHandler(IJwtTokenService jwtTokenService)
    {
        _jwtTokenService = jwtTokenService;
    }

    public Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Email, FixedEmail, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(request.Password, FixedPassword, StringComparison.Ordinal))
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        var token = _jwtTokenService.GenerateToken(request.Email, "User");
        return Task.FromResult(new LoginResult(token, request.Email));
    }
}
