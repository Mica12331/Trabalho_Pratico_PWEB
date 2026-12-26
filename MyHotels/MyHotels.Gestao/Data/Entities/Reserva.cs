using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyHotels.Gestao.Data.Entities
{
    public class Reserva
    {
        public int Id { get; set; }

        public DateTime DataReserva { get; set; } = DateTime.UtcNow;

        public DateTime CheckIn { get; set; }

        public DateTime CheckOut { get; set; }

        // "Pendente", "Confirmada", "Rejeitada", "Expedida"
        [Required, MaxLength(30)]
        public string Estado { get; set; } = "Pendente";

        public bool Pago { get; set; } = false;

        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorTotal { get; set; }

        // Cliente que fez a reserva
        [Required]
        public string ClienteId { get; set; } = string.Empty;
        public ApplicationUser? Cliente { get; set; }

        // Regra do enunciado: 1 reserva = apenas 1 Hotel/Aparthotel
        public int HotelId { get; set; }
        public Hotel? Hotel { get; set; }

        public ICollection<ItemReserva> Itens { get; set; } = new List<ItemReserva>();
    }
}