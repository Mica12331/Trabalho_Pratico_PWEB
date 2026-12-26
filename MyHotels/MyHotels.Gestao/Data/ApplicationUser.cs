using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MyHotels.Gestao.Data
{
    public class ApplicationUser : IdentityUser
    {
        [Required, MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Apelido { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? NIF { get; set; }

        [MaxLength(200)]
        public string? Morada { get; set; }

        // "Pendente" (quando o cliente se regista) ou "Activo"
        [Required, MaxLength(20)]
        public string Estado { get; set; } = "Pendente";
    }
}