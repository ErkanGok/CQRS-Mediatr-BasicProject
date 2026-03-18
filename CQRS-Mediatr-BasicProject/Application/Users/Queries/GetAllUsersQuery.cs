using Application.Users.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.Queries
{
	// IRequest<List<UserDto>> → Handler List<UserDto> dönecek
	public class GetAllUsersQuery : IRequest<List<UserDto>>
	{
		// Parametre gerekirse ekleyebilirsin (örn: paging/filter)
		public GetAllUsersQuery() { }
	}
}
