using Stacker.Application.Commands.CreateSkill;
using Stacker.Application.Commands.DeleteSkill;
using Stacker.Application.Commands.UpdateSkill;
using Stacker.Application.Queries.GetAllSkills;
using Stacker.Application.Queries.GetSkillById;
using Stacker.Application.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Stacker.API.Controllers;

[ApiController]
[Route("api/skills")]
[Produces("application/json")]
[Authorize]
public class SkillsController : ControllerBase
{
    private readonly ISender _sender;
    public SkillsController(ISender sender)
    {
        _sender = sender;
    }

    // GET: api/skills
    [HttpGet]
    [ProducesResponseType(typeof(List<SkillViewModel>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
    {
        var skills = await _sender.Send(new GetAllSkillsQuery());

        return Ok(skills);
    }

    // GET: api/skills/1
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SkillViewModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var skill = await _sender.Send(new GetSkillByIdQuery(id));

        if (skill == null)
            return NotFound();

        return Ok(skill);
    }

    // POST: api/skills
    [HttpPost]
    [ProducesResponseType(typeof(SkillViewModel), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Post([FromBody] CreateSkillCommand command)
    {
        var id = await _sender.Send(command);
        var skill = await _sender.Send(new GetSkillByIdQuery(id));

        if (skill is null)
            return NotFound();

        return CreatedAtAction(nameof(GetById), new { id }, skill);
    }

    // PUT: api/skills/1
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put(int id, [FromBody] UpdateSkillCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        var skill = await _sender.Send(new GetSkillByIdQuery(id));

        if (skill is null)
            return NotFound();

        await _sender.Send(command);

        return NoContent();
    }

    // DELETE: api/skills/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var skill = await _sender.Send(new GetSkillByIdQuery(id));

        if (skill is null)
            return NotFound();

        await _sender.Send(new DeleteSkillCommand(id));

        return NoContent();
    }
}
