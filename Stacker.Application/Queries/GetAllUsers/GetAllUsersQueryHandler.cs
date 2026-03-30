using Stacker.Application.ViewModels;
using Stacker.Core.Repositories;
using MediatR;

namespace Stacker.Application.Queries.GetAllUsers;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserViewModel>>
{
    private readonly IUserRepository _userRepository;

    public GetAllUsersQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<UserViewModel>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetAllAsync();

        return users
            .Select(u => new UserViewModel(u.Id, u.FullName, u.Email))
            .ToList();
    }
}
