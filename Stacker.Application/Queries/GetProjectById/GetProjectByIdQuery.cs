using Stacker.Application.ViewModels;
using MediatR;

namespace Stacker.Application.Queries.GetProjectById;

public class GetProjectByIdQuery : IRequest<ProjectDetailsViewModel?>
{
    public GetProjectByIdQuery(int id)
    {
        Id = id;
    }
    public int Id { get; set; }
}
