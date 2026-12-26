namespace MyHotels.API.DTOs
{
    public class RegistoDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Apelido { get; set; } = string.Empty;
        public string? NIF { get; set; }
        public string? Morada { get; set; }
        public string? Telefone { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class AuthRespostaDto
    {
        public string Token { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
    }

    public class HotelDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int Estrelas { get; set; }
        public string Localizacao { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string? ImagemUrl { get; set; }
    }

    public class CategoriaDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string? ImagemUrl { get; set; }
    }

    public class AlojamentoDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string? Caracteristicas { get; set; }
        public decimal PrecoPorNoite { get; set; }
        public int CapacidadePessoas { get; set; }
        public int StockDisponivel { get; set; }
        public string? ImagemUrl { get; set; }
        public bool DisponivelParaReserva { get; set; }
        public int HotelId { get; set; }
        public string HotelNome { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public string CategoriaNome { get; set; } = string.Empty;
    }

    public class ItemReservaInputDto
    {
        public int AlojamentoId { get; set; }
        public int Quantidade { get; set; }
    }

    public class CriarReservaDto
    {
        public int HotelId { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public List<ItemReservaInputDto> Itens { get; set; } = new();
    }

    public class ItemReservaDto
    {
        public string AlojamentoNome { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }

    public class ReservaDto
    {
        public int Id { get; set; }
        public DateTime DataReserva { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public string Estado { get; set; } = string.Empty;
        public bool Pago { get; set; }
        public decimal ValorTotal { get; set; }
        public string HotelNome { get; set; } = string.Empty;
        public List<ItemReservaDto> Itens { get; set; } = new();
    }
}