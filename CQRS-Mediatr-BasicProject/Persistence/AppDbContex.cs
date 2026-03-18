using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence
{
	public class AppDbContext : DbContext
	{
		public DbSet<User> Users { get; set; }

		public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
		{
		}

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("server = DESKTOP-USU0VHS\\SQLEXPRESS02; initial catalog = CQRS-Mediatr-BasicProject; integrated security = true;TrustServerCertificate=True; ");
		}
	}
}
