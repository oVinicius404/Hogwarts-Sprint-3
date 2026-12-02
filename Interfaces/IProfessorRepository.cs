using Hogwarts_Academico.Models;

namespace Hogwarts_Academico.Interfaces
{
    public interface IProfessorRepository
    {
        Task<IEnumerable<Professor>> ObterTodosAsync();
        Task<Professor?> ObterPorIdAsync(int id);
        Task<Professor> AdicionarAsync(Professor professor);
        Task<Professor> AtualizarAsync(Professor professor);
        Task<bool> DeletarAsync(int id);
    }
}