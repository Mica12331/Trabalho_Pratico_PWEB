using System.ComponentModel.DataAnnotations;

namespace MyHotels.Gestao.Data.Entities
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required, MaxLength(80)]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Descricao { get; set; }

        [MaxLength(255)]
        public string? ImagemUrl { get; set; }

        public bool Ativa { get; set; } = true;

        public ICollection<Alojamento> Alojamentos { get; set; } = new List<Alojamento>();
    }
}