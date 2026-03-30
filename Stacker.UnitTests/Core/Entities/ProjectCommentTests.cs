using Stacker.Core.Entities;

namespace Stacker.UnitTests.Core.Entities;

public class ProjectCommentTests
{
    [Fact]
    public void Constructor_ShouldInitializeCommentWithDefaultState()
    {
        var beforeCreation = DateTime.Now;
        var comment = new ProjectComment("Great job!", 10, 20);
        var afterCreation = DateTime.Now;

        Assert.Equal("Great job!", comment.Content);
        Assert.Equal(10, comment.IdProject);
        Assert.Equal(20, comment.IdUser);
        Assert.True(comment.CreatedAt >= beforeCreation && comment.CreatedAt <= afterCreation);
        Assert.Null(comment.Project);
        Assert.Null(comment.User);
    }
}

