using Stacker.Application.ViewModels;
using MediatR;

namespace Stacker.Application.Queries.GetAllUsers;

public class GetAllUsersQuery : IRequest<List<UserViewModel>>
{
}
