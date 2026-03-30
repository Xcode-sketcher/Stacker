using Stacker.Application.Commands.CreateProject;
using Stacker.Application.Validators;

namespace Stacker.UnitTests.Application.Validators;

public class CreateProjectCommandValidatorTests
{
    private readonly CreateProjectCommandValidator _validator = new();

    [Fact]
    public void ValidCommand_ShouldBeValid()
    {
        var command = new CreateProjectCommand
        {
            Title = "New Project",
            Description = "Description of the new project",
            IdClient = 1,
            IdFreelancer = 2,
            TotalCost = 1000
        };

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void InvalidCommand_ShouldContainErrorsForRequiredFields()
    {
        var command = new CreateProjectCommand();

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateProjectCommand.Title));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateProjectCommand.Description));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateProjectCommand.IdClient));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateProjectCommand.IdFreelancer));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateProjectCommand.TotalCost));
    }
}

