using Hogwarts_Academico.DTOs;
using Hogwarts_Academico.Models;

namespace Hogwarts_Academico.Interfaces
{
    public interface IProfessorService
    {
        Task<IEnumerable<Professor>> ListarTodosAsync();
        Task<Professor?> BuscarPorIdAsync(int id);
        Task<Professor> CadastrarAsync(ProfessorDTO dto);
        Task<Professor?> AtualizarAsync(int id, ProfessorDTO dto);
        Task<bool> RemoverAsync(int id);
    }
}