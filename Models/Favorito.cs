using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PrimeVideoWeb.Models;

public class Favorito
{
    [Key]
    public int FavoritoId { get; set; }

    [Required, MaxLength(450)]
    public string UsuarioId { get; set; } = "";

    [Required]
    public int ContenidoId { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public IdentityUser? Usuario { get; set; }
}