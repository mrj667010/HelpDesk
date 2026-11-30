using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Models;

public sealed class CreateTicketViewModel
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(200, ErrorMessage = "El título no puede superar los 200 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(4000, ErrorMessage = "La descripción no puede superar los 4000 caracteres.")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = string.Empty;
}

public sealed class TicketListItemViewModel
{
    public int Id { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public DateTime FechaCreacion { get; init; }
}

public sealed class AdminTicketListItemViewModel
{
    public int Id { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public DateTime FechaCreacion { get; init; }
    public PrioridadTicket Prioridad { get; init; }
    public DateTime? FechaLimite { get; init; }
    public string UsuarioEmail { get; init; } = string.Empty;
    public string AdministradorEmail { get; init; } = string.Empty;
}

public sealed class EditTicketViewModel
{
    public int Id { get; init; }

    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(200, ErrorMessage = "El título no puede superar los 200 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(4000, ErrorMessage = "La descripción no puede superar los 4000 caracteres.")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = string.Empty;

    [DataType(DataType.DateTime)]
    [Display(Name = "Fecha de creación")]
    public DateTime FechaCreacion { get; set; }

    [Required]
    [Display(Name = "Prioridad")]
    public PrioridadTicket Prioridad { get; set; } = PrioridadTicket.Media;

    [Display(Name = "Fecha límite")]
    [DataType(DataType.DateTime)]
    public DateTime? FechaLimite { get; set; }

    [Display(Name = "Administrador asignado")]
    public string? AdministradorAsignadoId { get; set; }

    public string UsuarioEmail { get; init; } = string.Empty;
    public IReadOnlyList<AdminUserOptionViewModel> Administradores { get; set; } = [];
}

public sealed class AdminUserOptionViewModel
{
    public string Id { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
}
