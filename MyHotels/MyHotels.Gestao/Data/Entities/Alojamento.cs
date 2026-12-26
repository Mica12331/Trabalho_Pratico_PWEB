using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyHotels.Gestao.Data.Entities
{
    public class Alojamento
    {
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(600)]
        public string? Descricao { get; set; }

        [MaxLength(400)]
        public string? Caracteristicas { get; set; } // Ex: "Wi-Fi, Varanda, Vista Mar, AC"

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecoPorNoite { get; set; }

        public int CapacidadePessoas { get; set; } = 2;

        public int StockDisponivel { get; set; } = 1;

        [MaxLength(255)]
        public string? ImagemUrl { get; set; }

        // Controla se aparece aos clientes
        public bool Visivel { get; set; } = true;

        // Controla se pode ser reservado ou é apenas listagem informativa
        public bool DisponivelParaReserva { get; set; } = true;

        // Relações
        public int HotelId { get; set; }
        public Hotel? Hotel { get; set; }

        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        public ICollection<ItemReserva> ItensReserva { get; set; } = new List<ItemReserva>();
    }
}