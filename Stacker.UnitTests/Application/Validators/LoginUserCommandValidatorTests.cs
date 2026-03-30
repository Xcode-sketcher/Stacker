using Stacker.Application.Commands.LoginUser;
using Stacker.Application.Validators;

namespace Stacker.UnitTests.Application.Validators;

public class LoginUserCommandValidatorTests
{
    private readonly LoginUserCommandValidator _validator = new();

    [Fact]
    public void ValidCommand_ShouldBeValid()
    {
        var command = new LoginUserCommand
        {
            Email = "john.doe@email.com",
            Password = "Strong@123"
        };

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void MissingEmail_ShouldBeInvalid()
    {
        var command = new LoginUserCommand
        {
            Email = string.Empty,
            Password = "Strong@123"
        };

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(LoginUserCommand.Email));
    }
}

