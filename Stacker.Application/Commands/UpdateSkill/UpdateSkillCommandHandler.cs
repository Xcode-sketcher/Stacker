using Stacker.Core.Repositories;
using MediatR;

namespace Stacker.Application.Commands.UpdateSkill;

public class UpdateSkillCommandHandler : IRequestHandler<UpdateSkillCommand>
{
    private readonly ISkillRepository _skillRepository;

    public UpdateSkillCommandHandler(ISkillRepository skillRepository)
    {
        _skillRepository = skillRepository;
    }

    public async Task<Unit> Handle(UpdateSkillCommand request, CancellationToken cancellationToken)
    {
        var skill = await _skillRepository.GetByIdAsync(request.Id);

        if (skill is null) return Unit.Value;

        skill.Update(request.Description);
        await _skillRepository.UpdateAsync(skill);
        return Unit.Value;
    }
}
