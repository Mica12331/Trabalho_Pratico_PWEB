using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyHotels.API.Data;
using MyHotels.API.Data.Entities;
using MyHotels.API.DTOs;

namespace MyHotels.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Cliente")]
    public class ReservasController(ApplicationDbContext db) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<ReservaDto>> CriarReserva([FromBody] CriarReservaDto dto)
        {
            var clienteId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(clienteId))
                return Unauthorized();

            int noites = (dto.CheckOut.Date - dto.CheckIn.Date).Days;
            if (noites <= 0)
                return BadRequest("A data de Check-Out tem de ser posterior ao Check-In.");

            if (dto.Itens.Count == 0)
                return BadRequest("Seleciona pelo menos um alojamento.");

            var reserva = new Reserva
            {
                ClienteId = clienteId,
                HotelId = dto.HotelId,
                CheckIn = dto.CheckIn.Date,
                CheckOut = dto.CheckOut.Date,
                Estado = "Pendente",
                Pago = false,
                DataReserva = DateTime.UtcNow
            };

            decimal total = 0;

            foreach (var itemInput in dto.Itens)
            {
                if (itemInput.Quantidade <= 0)
                    return BadRequest("Quantidade inválida.");

                var aloj = await db.Alojamentos.FindAsync(itemInput.AlojamentoId);
                if (aloj == null || !aloj.Visivel || !aloj.DisponivelParaReserva)
                    return BadRequest($"Alojamento #{itemInput.AlojamentoId} não está disponível para reserva.");

                // Regra do enunciado: 1 reserva só pode ter alojamentos do mesmo Hotel
                if (aloj.HotelId != dto.HotelId)
                    return BadRequest("Todos os alojamentos da reserva têm de pertencer ao mesmo hotel.");

                if (aloj.StockDisponivel < itemInput.Quantidade)
                    return BadRequest($"Stock insuficiente para {aloj.Nome}.");

                reserva.Itens.Add(new ItemReserva
                {
                    AlojamentoId = aloj.Id,
                    Quantidade = itemInput.Quantidade,
                    PrecoUnitario = aloj.PrecoPorNoite
                });

                total += aloj.PrecoPorNoite * itemInput.Quantidade * noites;
            }

            reserva.ValorTotal = total;
            db.Reservas.Add(reserva);
            await db.SaveChangesAsync();

            return Ok(new { reserva.Id, reserva.ValorTotal, reserva.Estado });
        }

        [HttpPost("{id}/pagar")]
        public async Task<IActionResult> SimularPagamento(int id)
        {
            var clienteId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var reserva = await db.Reservas.FirstOrDefaultAsync(r => r.Id == id && r.ClienteId == clienteId);

            if (reserva == null)
                return NotFound("Reserva não encontrada.");

            reserva.Pago = true;
            await db.SaveChangesAsync();

            return Ok(new { mensagem = "Pagamento simulado com sucesso!" });
        }

        [HttpGet("minhas")]
        public async Task<ActionResult<List<ReservaDto>>> MinhasReservas()
        {
            var clienteId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var lista = await db.Reservas
                .Include(r => r.Hotel)
                .Include(r => r.Itens)
                    .ThenInclude(i => i.Alojamento)
                .Where(r => r.ClienteId == clienteId)
                .OrderByDescending(r => r.DataReserva)
                .Select(r => new ReservaDto
                {
                    Id = r.Id,
                    DataReserva = r.DataReserva,
                    CheckIn = r.CheckIn,
                    CheckOut = r.CheckOut,
                    Estado = r.Estado,
                    Pago = r.Pago,
                    ValorTotal = r.ValorTotal,
                    HotelNome = r.Hotel != null ? r.Hotel.Nome : "",
                    Itens = r.Itens.Select(i => new ItemReservaDto
                    {
                        AlojamentoNome = i.Alojamento != null ? i.Alojamento.Nome : "",
                        Quantidade = i.Quantidade,
                        PrecoUnitario = i.PrecoUnitario
                    }).ToList()
                })
                .ToListAsync();

            return Ok(lista);
        }
    }
}