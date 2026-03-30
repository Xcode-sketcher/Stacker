using MediatR;

namespace Stacker.Application.Commands.DeleteProject;

public class DeleteProjectCommand : IRequest
{
    public DeleteProjectCommand(int id)
    {
        Id = id;
    }
    public int Id { get; set; }
}
