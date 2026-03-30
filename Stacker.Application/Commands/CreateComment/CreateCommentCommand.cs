using MediatR;

namespace Stacker.Application.Commands.CreateComment;

public class CreateCommentCommand : IRequest
{
    public string Content { get; set; } = string.Empty;
    public int IdProject { get; set; }
    public int IdUser { get; set; }
}
