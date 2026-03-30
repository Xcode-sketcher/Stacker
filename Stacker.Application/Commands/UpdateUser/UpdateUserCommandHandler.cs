using Stacker.Core.Repositories;
using MediatR;

namespace Stacker.Application.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);

        if (user is null) return Unit.Value;

        user.Update(request.FullName, request.Email);
        await _userRepository.UpdateAsync(user);
        return Unit.Value;
    }
}
