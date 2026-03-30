using Stacker.Application.ViewModels;
using MediatR;

namespace Stacker.Application.Queries.GetUserById;

public class GetUserByIdQuery : IRequest<UserDetailsViewModel?>
{
    public GetUserByIdQuery(int id)
    {
        Id = id;
    }
    public int Id { get; set; }
}
