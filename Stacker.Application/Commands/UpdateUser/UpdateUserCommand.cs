using MediatR;

namespace Stacker.Application.Commands.UpdateUser;

public class UpdateUserCommand : IRequest
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
