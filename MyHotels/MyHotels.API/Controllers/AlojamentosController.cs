using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyHotels.API.Data;
using MyHotels.API.DTOs;

namespace MyHotels.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlojamentosController(ApplicationDbContext db) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<AlojamentoDto>>> GetAlojamentos(
            [FromQuery] int? hotelId,
            [FromQuery] int? categoriaId)
        {
            var query = db.Alojamentos
                .Include(a => a.Hotel)
                .Include(a => a.Categoria)
                .Where(a => a.Visivel && a.Hotel != null && a.Hotel.Ativo);

            if (hotelId.HasValue && hotelId > 0)
                query = query.Where(a => a.HotelId == hotelId.Value);

            if (categoriaId.HasValue && categoriaId > 0)
                query = query.Where(a => a.CategoriaId == categoriaId.Value);

            var lista = await query
                .OrderBy(a => a.Nome)
                .Select(a => new AlojamentoDto
                {
                    Id = a.Id,
                    Nome = a.Nome,
                    Descricao = a.Descricao,
                    Caracteristicas = a.Caracteristicas,
                    PrecoPorNoite = a.PrecoPorNoite,
                    CapacidadePessoas = a.CapacidadePessoas,
                    StockDisponivel = a.StockDisponivel,
                    ImagemUrl = a.ImagemUrl,
                    DisponivelParaReserva = a.DisponivelParaReserva,
                    HotelId = a.HotelId,
                    HotelNome = a.Hotel!.Nome,
                    CategoriaId = a.CategoriaId,
                    CategoriaNome = a.Categoria!.Nome
                })
                .ToListAsync();

            return Ok(lista);
        }

        // Regra do enunciado: alojamento em destaque escolhido aleatoriamente
        [HttpGet("destaque")]
        public async Task<ActionResult<AlojamentoDto>> GetDestaqueAleatorio()
        {
            var visiveis = await db.Alojamentos
                .Include(a => a.Hotel)
                .Include(a => a.Categoria)
                .Where(a => a.Visivel && a.Hotel != null && a.Hotel.Ativo)
                .ToListAsync();

            if (visiveis.Count == 0)
                return NotFound("Sem alojamentos disponíveis.");

            var escolhido = visiveis[Random.Shared.Next(visiveis.Count)];

            return Ok(new AlojamentoDto
            {
                Id = escolhido.Id,
                Nome = escolhido.Nome,
                Descricao = escolhido.Descricao,
                Caracteristicas = escolhido.Caracteristicas,
                PrecoPorNoite = escolhido.PrecoPorNoite,
                CapacidadePessoas = escolhido.CapacidadePessoas,
                StockDisponivel = escolhido.StockDisponivel,
                ImagemUrl = escolhido.ImagemUrl,
                DisponivelParaReserva = escolhido.DisponivelParaReserva,
                HotelId = escolhido.HotelId,
                HotelNome = escolhido.Hotel!.Nome,
                CategoriaId = escolhido.CategoriaId,
                CategoriaNome = escolhido.Categoria!.Nome
            });
        }
    }
}