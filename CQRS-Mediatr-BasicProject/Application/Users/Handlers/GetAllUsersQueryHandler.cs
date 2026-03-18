using Application.Users.DTOs;
using Application.Users.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Users.Handlers
{
	public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserDto>>
	{
		private readonly AppDbContext _context;

		public GetAllUsersQueryHandler(AppDbContext context)
		{
			_context = context;
		}

		public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
		{
			// EF Core üzerinden sadece gerekli alanları çekiyoruz (projection)
			return await _context.Users
				.Select(u => new UserDto
				{
					Id = u.Id,
					Name = u.Name,
					Email = u.Email
				})
				.ToListAsync(cancellationToken);
		}
	}
}
