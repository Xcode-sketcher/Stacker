using Stacker.Core.Repositories;
using MediatR;

namespace Stacker.Application.Commands.UpdateProject;

public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand>
{
    private readonly IProjectRepository _projectRepository;

    public UpdateProjectCommandHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<Unit> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(request.Id);

        if (project is null) return Unit.Value;

        project.Update(request.Title, request.Description, request.TotalCost);

        await _projectRepository.UpdateAsync(project);
        return Unit.Value;
    }
}
