using Consultorio.Domain.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Consultorio.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<Usuario> Usuarios { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

    }
}
