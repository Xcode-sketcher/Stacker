using MediatR;

namespace Stacker.Application.Commands.UpdateSkill;

public class UpdateSkillCommand : IRequest
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
}
