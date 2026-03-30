namespace Stacker.Core.Entities;

public class ProjectComment : BaseEntity
{
    public ProjectComment(string content, int idProject, int idUser)
    {
        Content = content;
        IdProject = idProject;
        IdUser = idUser;
        CreatedAt = DateTime.Now;
    }
    public string Content { get; private set; }
    public int IdProject { get; private set; }
    public int IdUser { get; private set; }
    public Project Project { get; private set; } = null!;
    public User User { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
}