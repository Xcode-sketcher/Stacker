using Stacker.Core.Entities;
using Stacker.Core.Repositories;
using MediatR;

namespace Stacker.Application.Commands.CreateComment;

public class CreateCommentCommandHandler : IRequestHandler<CreateCommentCommand>
{
    private readonly IProjectRepository _projectRepository;

    public CreateCommentCommandHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<Unit> Handle(CreateCommentCommand request, CancellationToken cancellationToken)
    {
        var comment = new ProjectComment(request.Content, request.IdProject, request.IdUser);

        await _projectRepository.CreateCommentAsync(comment);
        return Unit.Value;
    }
}
