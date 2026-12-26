using System.ComponentModel.DataAnnotations.Schema;

namespace MyHotels.Gestao.Data.Entities
{
    public class ItemReserva
    {
        public int Id { get; set; }

        public int ReservaId { get; set; }
        public Reserva? Reserva { get; set; }

        public int AlojamentoId { get; set; }
        public Alojamento? Alojamento { get; set; }

        public int Quantidade { get; set; } = 1;

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecoUnitario { get; set; }
    }
}