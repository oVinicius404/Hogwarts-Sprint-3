using Hogwarts_Academico.DTOs;
using Hogwarts_Academico.Interfaces;
using Hogwarts_Academico.Models;

namespace Hogwarts_Academico.Services
{
    public class ProfessorService : IProfessorService
    {
        private readonly IProfessorRepository _repository;

        private static readonly string[] CasasValidas =
        {
            "Grifinória", "Sonserina", "Corvinal", "Lufa-Lufa"
        };

        public ProfessorService(IProfessorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Professor>> ListarTodosAsync()
        {
            return await _repository.ObterTodosAsync();
        }

        public async Task<Professor?> BuscarPorIdAsync(int id)
        {
            return await _repository.ObterPorIdAsync(id);
        }

        public async Task<Professor> CadastrarAsync(ProfessorDTO dto)
        {
            ValidarCasa(dto.Casa);

            var novoProfessor = new Professor
            {
                Nome = dto.Nome.Trim(),
                Casa = FormatarCasa(dto.Casa),
                Materia = dto.Materia.Trim(),
                Salario = dto.Salario
            };

            return await _repository.AdicionarAsync(novoProfessor);
        }

        public async Task<Professor?> AtualizarAsync(int id, ProfessorDTO dto)
        {
            var professorExistente = await _repository.ObterPorIdAsync(id);
            if (professorExistente == null)
                return null;

            ValidarCasa(dto.Casa);

            professorExistente.Nome = dto.Nome.Trim();
            professorExistente.Casa = FormatarCasa(dto.Casa);
            professorExistente.Materia = dto.Materia.Trim();
            professorExistente.Salario = dto.Salario;

            return await _repository.AtualizarAsync(professorExistente);
        }

        public async Task<bool> RemoverAsync(int id)
        {
            return await _repository.DeletarAsync(id);
        }

        private void ValidarCasa(string casa)
        {
            bool valida = CasasValidas.Any(c =>
                c.Equals(casa.Trim(), StringComparison.OrdinalIgnoreCase));

            if (!valida)
            {
                throw new ArgumentException(
                    "Casa inválida! Escolha entre: Grifinória, Sonserina, Corvinal ou Lufa-Lufa.");
            }
        }

        private string FormatarCasa(string casa)
        {
            return CasasValidas.First(c =>
                c.Equals(casa.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}