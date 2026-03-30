using Stacker.Application.ViewModels;
using MediatR;

namespace Stacker.Application.Queries.GetAllProjects;

public class GetAllProjectsQuery : IRequest<List<ProjectViewModel>>
{
    public string? Query { get; set; }
}
