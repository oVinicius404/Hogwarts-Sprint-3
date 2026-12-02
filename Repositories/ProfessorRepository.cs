using Hogwarts_Academico.Data;
using Hogwarts_Academico.Interfaces;
using Hogwarts_Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Hogwarts_Academico.Repositories
{
    public class ProfessorRepository : IProfessorRepository
    {
        private readonly AppDbContext _context;

        public ProfessorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Professor>> ObterTodosAsync()
        {
            return await _context.Professores.ToListAsync();
        }

        public async Task<Professor?> ObterPorIdAsync(int id)
        {
            return await _context.Professores.FindAsync(id);
        }

        public async Task<Professor> AdicionarAsync(Professor professor)
        {
            _context.Professores.Add(professor);
            await _context.SaveChangesAsync();
            return professor;
        }

        public async Task<Professor> AtualizarAsync(Professor professor)
        {
            _context.Professores.Update(professor);
            await _context.SaveChangesAsync();
            return professor;
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var professor = await _context.Professores.FindAsync(id);
            if (professor == null) return false;

            _context.Professores.Remove(professor);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}