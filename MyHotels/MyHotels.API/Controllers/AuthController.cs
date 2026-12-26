using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MyHotels.API.Data;
using MyHotels.API.DTOs;

namespace MyHotels.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(
        UserManager<ApplicationUser> userManager,
        IConfiguration config) : ControllerBase
    {
        [HttpPost("registo")]
        public async Task<IActionResult> Registo([FromBody] RegistoDto dto)
        {
            if (await userManager.FindByEmailAsync(dto.Email) != null)
                return BadRequest("Já existe uma conta com esse email.");

            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                EmailConfirmed = true,
                Nome = dto.Nome,
                Apelido = dto.Apelido,
                NIF = dto.NIF,
                Morada = dto.Morada,
                PhoneNumber = dto.Telefone,
                Estado = "Pendente" // Regra do enunciado: cliente começa Pendente
            };

            var res = await userManager.CreateAsync(user, dto.Password);
            if (!res.Succeeded)
                return BadRequest(res.Errors.Select(e => e.Description));

            await userManager.AddToRoleAsync(user, "Cliente");
            return Ok(new { mensagem = "Registo efetuado! A conta aguarda ativação por um funcionário." });
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthRespostaDto>> Login([FromBody] LoginDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);
            if (user == null || !await userManager.CheckPasswordAsync(user, dto.Password))
                return Unauthorized("Email ou password inválidos.");

            if (user.Estado != "Activo")
                return Unauthorized("A tua conta ainda está pendente de ativação.");

            var roles = await userManager.GetRolesAsync(user);
            var token = GerarTokenJwt(user, roles);

            return Ok(new AuthRespostaDto
            {
                Token = token,
                Email = user.Email!,
                Nome = $"{user.Nome} {user.Apelido}"
            });
        }

        private string GerarTokenJwt(ApplicationUser user, IList<string> roles)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Email, user.Email ?? ""),
                new(ClaimTypes.Name, $"{user.Nome} {user.Apelido}")
            };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(6),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}