using Application.Users.Commands;
using Application.Users.DTOs;
using Application.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
	private readonly IMediator _mediator;

	public UsersController(IMediator mediator)
	{
		_mediator = mediator;
	}

	// POST api/users
	[HttpPost]
	public async Task<IActionResult> Create([FromBody] CreateUserCommand command)
	{
		var userId = await _mediator.Send(command);
		return Ok(new { Id = userId });
	}

	// GET api/users
	[HttpGet]
	public async Task<ActionResult<List<UserDto>>> GetAll()
	{
		var users = await _mediator.Send(new GetAllUsersQuery());
		return Ok(users);
	}
}