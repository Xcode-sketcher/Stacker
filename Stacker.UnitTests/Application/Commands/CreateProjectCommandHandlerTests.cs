using Stacker.Application.Commands.CreateProject;
using Stacker.Core.Entities;
using Stacker.Core.Repositories;
using Moq;

namespace Stacker.UnitTests.Application.Commands;

public class CreateProjectCommandHandlerTests
{
    [Fact]
    public async Task InputDataIsValid_Executed_ReturnProjectId()
    {
        // Arrange
        var projectRepository = new Mock<IProjectRepository>();
        
        var createProjectCommand = new CreateProjectCommand
        {
            Title = "New Project",
            Description = "Description of the new project",
            IdClient = 1,
            IdFreelancer = 2,
            TotalCost = 1000
        };
        
        var createProjectCommandHandler = new CreateProjectCommandHandler(projectRepository.Object);
        
        // Act
        var id = await  createProjectCommandHandler.Handle(createProjectCommand, CancellationToken.None);
        
        // Assert
        Assert.True(id >= 0);
        
        projectRepository.Verify(pr => pr.CreateAsync(It.IsAny<Project>()), Times.Once);
    }
}