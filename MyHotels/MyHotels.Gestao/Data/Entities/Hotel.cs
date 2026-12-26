using System.ComponentModel.DataAnnotations;

namespace MyHotels.Gestao.Data.Entities
{
    public class Hotel
    {
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string Nome { get; set; } = string.Empty;

        // "Hotel" ou "Aparthotel"
        [Required, MaxLength(30)]
        public string Tipo { get; set; } = "Hotel";

        [Range(1, 5)]
        public int Estrelas { get; set; } = 4;

        [Required, MaxLength(120)]
        public string Localizacao { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descricao { get; set; }

        [MaxLength(255)]
        public string? ImagemUrl { get; set; }

        public bool Ativo { get; set; } = true;

        public ICollection<Alojamento> Alojamentos { get; set; } = new List<Alojamento>();
    }
}