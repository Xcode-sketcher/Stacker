using MediatR;

namespace Stacker.Application.Commands.CreateSkill;

public class CreateSkillCommand : IRequest<int>
{
    public string Description { get; set; } = string.Empty;
}
