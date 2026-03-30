using Stacker.Application.ViewModels;
using Stacker.Core.Repositories;
using MediatR;

namespace Stacker.Application.Queries.GetUserById;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDetailsViewModel?>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDetailsViewModel?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);

        if (user is null) return null;

        return new UserDetailsViewModel(user.Id, user.FullName, user.Email, user.BirthDate, user.CreatedAt, user.Active);
    }
}
