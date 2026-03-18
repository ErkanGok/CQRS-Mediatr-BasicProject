using MediatR;

namespace Application.Users.Commands;

// IRequest<int> → Handler'dan dönecek tipi belirtiyoruz (Id)
public class CreateUserCommand : IRequest<int>
{
	public string Name { get; set; }
	public string Email { get; set; }

	// Constructor ile initializer opsiyonel
	public CreateUserCommand(string name, string email)
	{
		Name = name;
		Email = email;
	}
}
