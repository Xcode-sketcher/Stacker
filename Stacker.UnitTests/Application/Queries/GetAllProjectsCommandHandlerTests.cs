using Stacker.Application.Queries.GetAllProjects;
using Stacker.Core.Entities;
using Stacker.Core.Repositories;
using Moq;

namespace Stacker.UnitTests.Application.Queries;

public class GetAllProjectsCommandHandlerTests
{
    [Fact]
    public async Task ThreeProjectsExist_Executed_ReturnThreeProjectViewModels()
    {
        // Arrange
        var projects = new List<Project>
        {
            new Project("Project 1", "Description 1", 1, 2, 1000),
            new Project("Project 2", "Description 2", 1, 2, 2000),
            new Project("Project 3", "Description 3", 1, 2, 3000)
        };

        var projectRepositoryMock = new Mock<IProjectRepository>();
        projectRepositoryMock.Setup(pr => pr.GetAllAsync().Result).Returns(projects);

        var getAllProjectsQuery = new GetAllProjectsQuery();
        var getAllProjectsQueryHandler = new GetAllProjectsQueryHandler(projectRepositoryMock.Object);

        // Act
        var projectViewModelList = await getAllProjectsQueryHandler.Handle(getAllProjectsQuery, CancellationToken.None);
        
        // Assert
        Assert.NotNull(projectViewModelList);
        Assert.NotEmpty(projectViewModelList);
        Assert.Equal(projects.Count, projectViewModelList.Count);
        
        projectRepositoryMock.Verify(pr => pr.GetAllAsync().Result, Times.Once);
    }
}