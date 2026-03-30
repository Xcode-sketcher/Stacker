using Stacker.Application.Commands.CreateUser;
using Stacker.Application.Validators;

namespace Stacker.UnitTests.Application.Validators;

public class CreateUserCommandValidatorTests
{
    private readonly CreateUserCommandValidator _validator = new();

    [Fact]
    public void ValidCommand_ShouldBeValid()
    {
        var command = new CreateUserCommand
        {
            FullName = "John Doe",
            Email = "john.doe@email.com",
            BirthDate = DateTime.Today.AddYears(-20),
            Password = "Strong@123",
            Role = "User"
        };

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("weak123")]
    [InlineData("Weakpass")]
    [InlineData("weak@123")]
    public void WeakPassword_ShouldBeInvalid(string password)
    {
        var command = new CreateUserCommand
        {
            FullName = "John Doe",
            Email = "john.doe@email.com",
            BirthDate = DateTime.Today.AddYears(-20),
            Password = password,
            Role = "User"
        };

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateUserCommand.Password));
    }
}

