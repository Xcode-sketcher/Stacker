using Stacker.Core.Entities;
using Stacker.Core.Enums;

namespace Stacker.UnitTests.Core.Entities;

public class ProjectTests
{
    [Fact]
    public void Constructor_ShouldInitializeProjectWithDefaultState()
    {
        var beforeCreation = DateTime.Now;
        var project = new Project("Nome De Teste", "Descrição de Teste", 1, 2, 10000);
        var afterCreation = DateTime.Now;

        Assert.Equal(ProjectStatusEnum.Created, project.Status);
        Assert.Null(project.StartedAt);
        Assert.Null(project.FinishedAt);
        Assert.Equal(1, project.IdClient);
        Assert.Equal(2, project.IdFreelancer);
        Assert.Equal(10000, project.TotalCost);
        Assert.True(project.CreatedAt >= beforeCreation && project.CreatedAt <= afterCreation);
        Assert.Empty(project.Comments);

        Assert.Equal("Nome De Teste", project.Title);
        Assert.Equal("Descrição de Teste", project.Description);
    }

    [Fact]
    public void Start_WhenProjectIsCreated_ShouldSetStatusToInProgress()
    {
        var project = new Project("Nome De Teste", "Descrição de Teste", 1, 2, 10000);

        project.Start();

        Assert.Equal(ProjectStatusEnum.InProgress, project.Status);
        Assert.NotNull(project.StartedAt);
    }

    [Fact]
    public void Finish_WhenProjectIsInProgress_ShouldSetStatusToFinished()
    {
        var project = new Project("Nome De Teste", "Descrição de Teste", 1, 2, 10000);

        project.Start();
        project.Finish();

        Assert.Equal(ProjectStatusEnum.Finished, project.Status);
        Assert.NotNull(project.FinishedAt);
    }

    [Fact]
    public void Cancel_WhenProjectIsCreated_ShouldSetStatusToCancelled()
    {
        var project = new Project("Nome De Teste", "Descrição de Teste", 1, 2, 10000);

        project.Cancel();

        Assert.Equal(ProjectStatusEnum.Cancelled, project.Status);
    }

    [Fact]
    public void Cancel_WhenProjectIsFinished_ShouldKeepStatusFinished()
    {
        var project = new Project("Nome De Teste", "Descrição de Teste", 1, 2, 10000);

        project.Start();
        project.Finish();
        project.Cancel();

        Assert.Equal(ProjectStatusEnum.Finished, project.Status);
    }

    [Fact]
    public void Update_ShouldChangeTitleDescriptionAndCost()
    {
        var project = new Project("Nome De Teste", "Descrição de Teste", 1, 2, 10000);

        project.Update("Novo Título", "Nova Descrição", 25000);

        Assert.Equal("Novo Título", project.Title);
        Assert.Equal("Nova Descrição", project.Description);
        Assert.Equal(25000, project.TotalCost);
    }
}