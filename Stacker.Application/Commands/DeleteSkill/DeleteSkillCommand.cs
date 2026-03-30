using MediatR;

namespace Stacker.Application.Commands.DeleteSkill;

public class DeleteSkillCommand : IRequest
{
    public DeleteSkillCommand(int id)
    {
        Id = id;
    }
    public int Id { get; set; }
}
