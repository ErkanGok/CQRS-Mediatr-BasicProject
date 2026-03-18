using Application.Users.Commands;
using Domain;
using MediatR;
using Persistence;

namespace Application.Users.Handlers;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, int>
{
	private readonly AppDbContext _context;

	// DI ile DbContext'i inject ediyoruz
	public CreateUserCommandHandler(AppDbContext context)
	{
		_context = context;
	}

	// Handle metodu MediatR tarafından çağrılır
	public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
	{
		// Yeni user entity oluştur
		var user = new User
		{
			Name = request.Name,
			Email = request.Email
		};

		// DbContext üzerinden ekleme yap
		_context.Users.Add(user);

		// Veritabanına kaydet
		await _context.SaveChangesAsync(cancellationToken);

		// Oluşturulan kullanıcının Id'sini döndür
		return user.Id;
	}
}

