using Stacker.Core.Entities;

namespace Stacker.UnitTests.Core.Entities;

public class UserSkillTests
{
    [Fact]
    public void Constructor_ShouldInitializeUserSkillWithIds()
    {
        var userSkill = new UserSkill(1, 2);

        Assert.Equal(1, userSkill.IdUser);
        Assert.Equal(2, userSkill.IdSkill);
        Assert.Null(userSkill.User);
        Assert.Null(userSkill.Skill);
    }
}

