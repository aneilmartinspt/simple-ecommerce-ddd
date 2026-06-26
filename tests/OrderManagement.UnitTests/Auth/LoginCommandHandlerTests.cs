using FluentAssertions;
using Moq;
using OrderManagement.Application.Auth.Commands.Login;
using OrderManagement.Application.Common.Interfaces;
using Xunit;

namespace OrderManagement.UnitTests.Auth;

public sealed class LoginCommandHandlerTests
{
    private readonly Mock<IJwtTokenService> _jwtTokenServiceMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _jwtTokenServiceMock = new Mock<IJwtTokenService>();
        _handler = new LoginCommandHandler(_jwtTokenServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsLoginResult()
    {
        const string expectedToken = "jwt.token.value";
        _jwtTokenServiceMock
            .Setup(s => s.GenerateToken(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(expectedToken);

        var command = new LoginCommand("dev@martech.com", "Senha@123");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Token.Should().Be(expectedToken);
        result.Email.Should().Be("dev@martech.com");
    }

    [Fact]
    public async Task Handle_InvalidEmail_ThrowsUnauthorizedAccessException()
    {
        var command = new LoginCommand("wrong@email.com", "Senha@123");

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Handle_InvalidPassword_ThrowsUnauthorizedAccessException()
    {
        var command = new LoginCommand("dev@martech.com", "WrongPassword");

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Handle_ValidCredentials_CallsGenerateToken()
    {
        _jwtTokenServiceMock
            .Setup(s => s.GenerateToken(It.IsAny<string>(), It.IsAny<string>()))
            .Returns("token");

        await _handler.Handle(new LoginCommand("dev@martech.com", "Senha@123"), CancellationToken.None);

        _jwtTokenServiceMock.Verify(s => s.GenerateToken("dev@martech.com", "User"), Times.Once);
    }
}
