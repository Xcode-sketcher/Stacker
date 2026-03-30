using Stacker.Application.ViewModels;
using Stacker.Core.Repositories;
using Stacker.Core.Services;
using MediatR;

namespace Stacker.Application.Commands.LoginUser;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginUserViewModel?>
{
    private readonly IAuthService _authService;
    private readonly IUserRepository _userRepository;
    public LoginUserCommandHandler(IAuthService authService, IUserRepository userRepository)
    {
        _authService = authService;
        _userRepository = userRepository;
    }
    public async Task<LoginUserViewModel?> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);

        if (user == null)
            return null;

        var passwordHash = _authService.ComputeSha256Hash(request.Password);

        if (user.Password != passwordHash)
            return null;

        var token = _authService.GenerateJwtToken(user.Email, user.Role);

        return new LoginUserViewModel(user.Email, token);
    }
}