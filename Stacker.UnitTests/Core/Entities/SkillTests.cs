using Stacker.Core.Entities;

namespace Stacker.UnitTests.Core.Entities;

public class SkillTests
{
    [Fact]
    public void Constructor_ShouldInitializeSkillWithDefaultState()
    {
        var beforeCreation = DateTime.Now;
        var skill = new Skill("C#");
        var afterCreation = DateTime.Now;

        Assert.Equal("C#", skill.Description);
        Assert.True(skill.CreatedAt >= beforeCreation && skill.CreatedAt <= afterCreation);
        Assert.Empty(skill.Users);
    }

    [Fact]
    public void Update_ShouldChangeDescription()
    {
        var skill = new Skill("C#");

        skill.Update(".NET");

        Assert.Equal(".NET", skill.Description);
    }
}

