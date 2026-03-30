using Stacker.Application.Commands.UpdateProject;
using Stacker.Application.Validators;

namespace Stacker.UnitTests.Application.Validators;

public class UpdateProjectCommandValidatorTests
{
    private readonly UpdateProjectCommandValidator _validator = new();

    [Fact]
    public void ValidCommand_ShouldBeValid()
    {
        var command = new UpdateProjectCommand
        {
            Id = 10,
            Title = "Updated Project",
            Description = "Updated description",
            TotalCost = 5000
        };

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void InvalidId_ShouldBeInvalid()
    {
        var command = new UpdateProjectCommand
        {
            Id = 0,
            Title = "Updated Project",
            Description = "Updated description",
            TotalCost = 5000
        };

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(UpdateProjectCommand.Id));
    }
}

