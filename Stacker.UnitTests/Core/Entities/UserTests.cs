using Stacker.Core.Entities;

namespace Stacker.UnitTests.Core.Entities;

public class UserTests
{
    [Fact]
    public void Constructor_ShouldInitializeUserWithDefaultState()
    {
        var beforeCreation = DateTime.Now;
        var user = new User("John Doe", "john.doe@email.com", new DateTime(1995, 1, 1), "Strong@123", "User");
        var afterCreation = DateTime.Now;

        Assert.Equal("John Doe", user.FullName);
        Assert.Equal("john.doe@email.com", user.Email);
        Assert.Equal(new DateTime(1995, 1, 1), user.BirthDate);
        Assert.Equal("Strong@123", user.Password);
        Assert.Equal("User", user.Role);
        Assert.True(user.Active);
        Assert.True(user.CreatedAt >= beforeCreation && user.CreatedAt <= afterCreation);
        Assert.Empty(user.Skills);
        Assert.Empty(user.OwnedProjects);
        Assert.Empty(user.FreelanceProjects);
        Assert.Empty(user.Comments);
    }

    [Fact]
    public void Update_ShouldChangeFullNameAndEmail()
    {
        var user = new User("John Doe", "john.doe@email.com", new DateTime(1995, 1, 1), "Strong@123", "User");

        user.Update("Jane Doe", "jane.doe@email.com");

        Assert.Equal("Jane Doe", user.FullName);
        Assert.Equal("jane.doe@email.com", user.Email);
    }
}

