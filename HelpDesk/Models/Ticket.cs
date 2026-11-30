using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Models;

public sealed class Ticket
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Titulo { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Descripcion { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    public PrioridadTicket Prioridad { get; set; } = PrioridadTicket.Media;

    public DateTime? FechaLimite { get; set; }

    [Required]
    public string UsuarioId { get; set; } = string.Empty;

    public ApplicationUser Usuario { get; set; } = null!;

    public string? AdministradorAsignadoId { get; set; }

    public ApplicationUser? AdministradorAsignado { get; set; }
}
