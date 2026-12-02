using Hogwarts_Academico.DTOs;
using Hogwarts_Academico.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hogwarts_Academico.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfessoresController : ControllerBase
    {
        private readonly IProfessorService _service;

        public ProfessoresController(IProfessorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ListarTodos()
        {
            var professores = await _service.ListarTodosAsync();
            return Ok(professores);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            var professor = await _service.BuscarPorIdAsync(id);
            if (professor == null)
                return NotFound(new { mensagem = "Professor não encontrado em Hogwarts." });

            return Ok(professor);
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar([FromBody] ProfessorDTO dto)
        {
            try
            {
                var criado = await _service.CadastrarAsync(dto);
                return CreatedAtAction(nameof(BuscarPorId), new { id = criado.Id }, criado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] ProfessorDTO dto)
        {
            try
            {
                var atualizado = await _service.AtualizarAsync(id, dto);
                if (atualizado == null)
                    return NotFound(new { mensagem = "Professor não encontrado para atualização." });

                return Ok(atualizado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover(int id)
        {
            var removido = await _service.RemoverAsync(id);
            if (!removido)
                return NotFound(new { mensagem = "Professor não encontrado para exclusão." });

            return NoContent();
        }
    }
}