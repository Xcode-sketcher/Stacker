using Stacker.Application.Commands.CreateComment;
using Stacker.Application.Commands.CreateProject;
using Stacker.Application.Commands.DeleteProject;
using Stacker.Application.Commands.FinishProject;
using Stacker.Application.Commands.StartProject;
using Stacker.Application.Commands.UpdateProject;
using Stacker.Application.Queries.GetAllProjects;
using Stacker.Application.Queries.GetProjectById;
using Stacker.Application.Queries.GetUserById;
using Stacker.Application.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Stacker.API.Controllers;

[ApiController]
[Route("api/projects")]
[Produces("application/json")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly ISender _sender;
    public ProjectsController(ISender sender)
    {
        _sender = sender;
    }

    // GET: api/projects?query=net-core
    [HttpGet]
    [ProducesResponseType(typeof(List<ProjectViewModel>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(string query)
    {
        var getAllProjectsQuery = new GetAllProjectsQuery { Query = query };
        var projects = await _sender.Send(getAllProjectsQuery);

        return Ok(projects);
    }

    // GET: api/projects/2
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProjectDetailsViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var project = await _sender.Send(new GetProjectByIdQuery(id));

        if (project == null)
            return NotFound();

        return Ok(project);
    }

    // POST: api/projects
    [HttpPost]
    [ProducesResponseType(typeof(ProjectDetailsViewModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Post([FromBody] CreateProjectCommand command)
    {
        var client = await _sender.Send(new GetUserByIdQuery(command.IdClient));
        if (client is null)
            return NotFound();

        var freelancer = await _sender.Send(new GetUserByIdQuery(command.IdFreelancer));
        if (freelancer is null)
            return NotFound();

        var projectId = await _sender.Send(command);
        var project = await _sender.Send(new GetProjectByIdQuery(projectId));

        if (project is null)
            return NotFound();

        return CreatedAtAction(nameof(GetById), new { id = projectId }, project);
    }

    // PUT: api/projects/2
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Client")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put(int id, [FromBody] UpdateProjectCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        var project = await _sender.Send(new GetProjectByIdQuery(id));

        if (project is null)
            return NotFound();

        await _sender.Send(command);

        return NoContent();
    }

    // DELETE: api/projects/2
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await _sender.Send(new GetProjectByIdQuery(id));

        if (project is null)
            return NotFound();

        await _sender.Send(new DeleteProjectCommand(id));

        return NoContent();
    }

    // POST: api/projects/2/comments
    [HttpPost("{id:int}/comments")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PostComment(int id, [FromBody] CreateCommentCommand command)
    {
        var project = await _sender.Send(new GetProjectByIdQuery(id));

        if (project is null)
            return NotFound();

        var user = await _sender.Send(new GetUserByIdQuery(command.IdUser));

        if (user is null)
            return NotFound();

        command.IdProject = id;
        await _sender.Send(command);

        return NoContent();
    }

    // POST: api/projects/2/start
    [HttpPost("{id:int}/start")]
    [Authorize(Roles = "Client")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Start(int id)
    {
        var project = await _sender.Send(new GetProjectByIdQuery(id));

        if (project is null)
            return NotFound();

        await _sender.Send(new StartProjectCommand(id));

        return NoContent();
    }

    // POST: api/projects/2/finish
    [HttpPost("{id:int}/finish")]
    [Authorize(Roles = "Client")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Finish(int id)
    {
        var project = await _sender.Send(new GetProjectByIdQuery(id));

        if (project is null)
            return NotFound();

        await _sender.Send(new FinishProjectCommand(id));

        return NoContent();
    }
}