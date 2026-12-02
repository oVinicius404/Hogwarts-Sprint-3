using Hogwarts_Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Hogwarts_Academico.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Professor> Professores { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }
}