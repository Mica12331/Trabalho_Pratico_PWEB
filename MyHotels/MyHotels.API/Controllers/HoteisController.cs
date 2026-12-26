using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyHotels.API.Data;
using MyHotels.API.DTOs;

namespace MyHotels.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HoteisController(ApplicationDbContext db) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<HotelDto>>> GetHoteis()
        {
            var hoteis = await db.Hoteis
                .Where(h => h.Ativo)
                .OrderBy(h => h.Nome)
                .Select(h => new HotelDto
                {
                    Id = h.Id,
                    Nome = h.Nome,
                    Tipo = h.Tipo,
                    Estrelas = h.Estrelas,
                    Localizacao = h.Localizacao,
                    Descricao = h.Descricao,
                    ImagemUrl = h.ImagemUrl
                })
                .ToListAsync();

            return Ok(hoteis);
        }

        [HttpGet("categorias")]
        public async Task<ActionResult<List<CategoriaDto>>> GetCategorias()
        {
            var cats = await db.Categorias
                .Where(c => c.Ativa)
                .OrderBy(c => c.Nome)
                .Select(c => new CategoriaDto
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Descricao = c.Descricao,
                    ImagemUrl = c.ImagemUrl
                })
                .ToListAsync();

            return Ok(cats);
        }
    }
}