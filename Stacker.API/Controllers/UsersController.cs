using Stacker.Application.Commands.CreateUser;
using Stacker.Application.Commands.DeleteUser;
using Stacker.Application.Commands.LoginUser;
using Stacker.Application.Commands.UpdateUser;
using Stacker.Application.Queries.GetAllUsers;
using Stacker.Application.Queries.GetUserById;
using Stacker.Application.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Stacker.API.Controllers;

[ApiController]
[Route("api/users")]
[Produces("application/json")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly ISender _sender;
    public UsersController(ISender sender)
    {
        _sender = sender;
    }

    // GET: api/users
    [HttpGet]
    [ProducesResponseType(typeof(List<UserViewModel>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
    {
        var users = await _sender.Send(new GetAllUsersQuery());

        return Ok(users);
    }

    // GET: api/users/1
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UserDetailsViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _sender.Send(new GetUserByIdQuery(id));

        if (user == null)
            return NotFound();

        return Ok(user);
    }

    // POST: api/users
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UserDetailsViewModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Post([FromBody] CreateUserCommand command)
    {
        var id = await _sender.Send(command);
        var user = await _sender.Send(new GetUserByIdQuery(id));

        if (user is null)
            return NotFound();

        return CreatedAtAction(nameof(GetById), new { id }, user);
    }

    // PUT: api/users/1
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put(int id, [FromBody] UpdateUserCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        var user = await _sender.Send(new GetUserByIdQuery(id));

        if (user is null)
            return NotFound();

        await _sender.Send(command);

        return NoContent();
    }

    // DELETE: api/users/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _sender.Send(new GetUserByIdQuery(id));

        if (user is null)
            return NotFound();

        await _sender.Send(new DeleteUserCommand(id));

        return NoContent();
    }

    // POST: api/users/login
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginUserViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
    {
        var loginUserViewModel = await _sender.Send(command);

        if (loginUserViewModel is null)
            return Unauthorized();

        return Ok(loginUserViewModel);
    }
    
    // POST: api/users/register
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UserDetailsViewModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] CreateUserCommand command)
    {
        var id = await _sender.Send(command);
        var user = await _sender.Send(new GetUserByIdQuery(id));

        if (user is null)
            return NotFound();

        return CreatedAtAction(nameof(GetById), new { id }, user);
    }
}
