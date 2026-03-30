namespace Stacker.Core.Entities;

public class Skill : BaseEntity
{
    public Skill(string description)
    {
        Description = description;
        CreatedAt = DateTime.Now;

        Users = new List<UserSkill>();
    }

    public string Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public List<UserSkill> Users { get; private set; }

    public void Update(string description)
    {
        Description = description;
    }
}