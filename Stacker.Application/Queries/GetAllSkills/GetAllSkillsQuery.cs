using Stacker.Application.ViewModels;
using MediatR;

namespace Stacker.Application.Queries.GetAllSkills;

public class GetAllSkillsQuery : IRequest<List<SkillViewModel>>
{
}
