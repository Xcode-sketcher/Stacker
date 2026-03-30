using MediatR;

namespace Stacker.Application.Commands.FinishProject;

public class FinishProjectCommand : IRequest
{
    public FinishProjectCommand(int id)
    {
        Id = id;
    }
    public int Id { get; set; }
}
