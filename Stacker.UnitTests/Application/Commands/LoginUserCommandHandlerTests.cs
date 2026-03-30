using Stacker.Application.Commands.LoginUser;
using Stacker.Core.Entities;
using Stacker.Core.Repositories;
using Stacker.Core.Services;
using Moq;

namespace Stacker.UnitTests.Application.Commands;

public class LoginUserCommandHandlerTests
{
    [Fact]
    public async Task ValidCredentials_ShouldReturnToken()
    {
        var authServiceMock = new Mock<IAuthService>();
        var userRepositoryMock = new Mock<IUserRepository>();

        var user = new User("John Doe", "john.doe@email.com", DateTime.Today.AddYears(-20), "hashed-password", "User");
        userRepositoryMock.Setup(repo => repo.GetByEmailAsync("john.doe@email.com")).ReturnsAsync(user);
        authServiceMock.Setup(service => service.ComputeSha256Hash("Strong@123")).Returns("hashed-password");
        authServiceMock.Setup(service => service.GenerateJwtToken(user.Email, user.Role)).Returns("token-value");

        var handler = new LoginUserCommandHandler(authServiceMock.Object, userRepositoryMock.Object);

        var result = await handler.Handle(new LoginUserCommand
        {
            Email = "john.doe@email.com",
            Password = "Strong@123"
        }, CancellationToken.None);

        var loginResult = result ?? throw new InvalidOperationException("Expected a successful login result.");

        Assert.Equal("john.doe@email.com", loginResult.Email);
        Assert.Equal("token-value", loginResult.Token);
    }

    [Fact]
    public async Task InvalidCredentials_ShouldReturnNull()
    {
        var authServiceMock = new Mock<IAuthService>();
        var userRepositoryMock = new Mock<IUserRepository>();

        userRepositoryMock.Setup(repo => repo.GetByEmailAsync("john.doe@email.com")).ReturnsAsync((User?)null);

        var handler = new LoginUserCommandHandler(authServiceMock.Object, userRepositoryMock.Object);

        var result = await handler.Handle(new LoginUserCommand
        {
            Email = "john.doe@email.com",
            Password = "Strong@123"
        }, CancellationToken.None);

        Assert.Null(result);
        authServiceMock.Verify(service => service.GenerateJwtToken(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }
}

