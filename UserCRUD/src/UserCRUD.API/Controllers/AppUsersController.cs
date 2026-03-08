using MediatR;
using Microsoft.AspNetCore.Mvc;
using UserCRUD.Application.Features.AppUsers.Commands.CreateAppUser;
using UserCRUD.Application.Features.AppUsers.Queries.GetAppUserById;
using UserCRUD.Application.Features.AppUsers.Queries.GetAllAppUsers;
using UserCRUD.Application.Features.AppUsers.Commands.UpdateAppUser;
using UserCRUD.Application.Features.AppUsers.Commands.DeleteAppUser;

namespace UserCRUD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppUsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public AppUsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("CreateUser")]
    public async Task<IActionResult> Create(CreateAppUserCommand command)
    {
        var id = await _mediator.Send(command);

        return Ok(id);
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetAppUserByIdQuery(id);

        var user = await _mediator.Send(query);

        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll()
    {
        var users = await _mediator.Send(new GetAllAppUsersQuery());

        return Ok(users);
    }

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateAppUserCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        var result = await _mediator.Send(command);

        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteAppUserCommand(id));

        if (!result)
            return NotFound();

        return NoContent();
    }
}