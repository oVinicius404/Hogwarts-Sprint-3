using Hogwarts_Academico.Data;
using Hogwarts_Academico.DTOs;
using Hogwarts_Academico.Models;
using Hogwarts_Academico.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hogwarts_Academico.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        public AuthController(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] LoginDTO dto)
        {
            if (await _context.Usuarios.AnyAsync(u => u.NomeDeUsuario == dto.NomeDeUsuario))
                return BadRequest(new { mensagem = "Este bruxo já possui cadastro no sistema." });

            var usuario = new Usuario
            {
                NomeDeUsuario = dto.NomeDeUsuario,
                Senha = dto.Senha,
                Cargo = "Admin"
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Usuário registrado com sucesso!" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.NomeDeUsuario == dto.NomeDeUsuario && u.Senha == dto.Senha);

            if (usuario == null)
                return Unauthorized(new { mensagem = "Usuário ou senha inválidos." });

            var token = _tokenService.GerarToken(usuario);
            return Ok(new { token, usuario = usuario.NomeDeUsuario });
        }
    }
}