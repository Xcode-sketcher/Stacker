using Stacker.Core.Entities;
using Stacker.Core.Repositories;
using MediatR;

namespace Stacker.Application.Commands.CreateProject;

public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, int>
{
    private readonly IProjectRepository _projectRepository;

    public CreateProjectCommandHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<int> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = new Project(
            request.Title,
            request.Description,
            request.IdClient,
            request.IdFreelancer,
            request.TotalCost);

        return await _projectRepository.CreateAsync(project);
    }
}