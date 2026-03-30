using Stacker.Application.ViewModels;
using MediatR;

namespace Stacker.Application.Queries.GetSkillById;

public class GetSkillByIdQuery : IRequest<SkillViewModel?>
{
    public GetSkillByIdQuery(int id)
    {
        Id = id;
    }
    public int Id { get; set; }
}
