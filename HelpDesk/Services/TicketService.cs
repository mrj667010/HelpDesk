using HelpDesk.Data;
using HelpDesk.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace HelpDesk.Services;

public sealed class TicketService(
    ApplicationDbContext dbContext,
    UserManager<ApplicationUser> userManager) : ITicketService
{
    public async Task<IReadOnlyList<TicketListItemViewModel>> GetUserTicketsAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        return await dbContext.Tickets
            .AsNoTracking()
            .Where(ticket => ticket.UsuarioId == userId)
            .OrderByDescending(ticket => ticket.FechaCreacion)
            .Select(ticket => new TicketListItemViewModel
            {
                Id = ticket.Id,
                Titulo = ticket.Titulo,
                Descripcion = ticket.Descripcion,
                FechaCreacion = ticket.FechaCreacion
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AdminTicketListItemViewModel>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Tickets
            .AsNoTracking()
            .OrderByDescending(ticket => ticket.FechaCreacion)
            .Select(ticket => new AdminTicketListItemViewModel
            {
                Id = ticket.Id,
                Titulo = ticket.Titulo,
                Descripcion = ticket.Descripcion,
                FechaCreacion = ticket.FechaCreacion,
                Prioridad = ticket.Prioridad,
                FechaLimite = ticket.FechaLimite,
                UsuarioEmail = ticket.Usuario.Email ?? string.Empty,
                AdministradorEmail = ticket.AdministradorAsignado == null
                    ? string.Empty
                    : ticket.AdministradorAsignado.Email ?? string.Empty
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<EditTicketViewModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await dbContext.Tickets
            .AsNoTracking()
            .Where(ticket => ticket.Id == id)
            .Select(ticket => new EditTicketViewModel
            {
                Id = ticket.Id,
                Titulo = ticket.Titulo,
                Descripcion = ticket.Descripcion,
                FechaCreacion = ticket.FechaCreacion,
                Prioridad = ticket.Prioridad,
                FechaLimite = ticket.FechaLimite,
                AdministradorAsignadoId = ticket.AdministradorAsignadoId,
                UsuarioEmail = ticket.Usuario.Email ?? string.Empty
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (result is not null)
        {
            result.Administradores = await GetAdministratorsAsync(cancellationToken);
        }

        return result;
    }

    public async Task<IReadOnlyList<AdminUserOptionViewModel>> GetAdministratorsAsync(
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var administrators = await userManager.GetUsersInRoleAsync("Administrador");

        return administrators
            .OrderBy(user => user.Email)
            .Select(user => new AdminUserOptionViewModel
            {
                Id = user.Id,
                Email = user.Email ?? user.UserName ?? user.Id
            })
            .ToList();
    }

    public async Task CreateAsync(
        string userId,
        CreateTicketViewModel model,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentNullException.ThrowIfNull(model);

        var ticket = new Ticket
        {
            Titulo = model.Titulo.Trim(),
            Descripcion = model.Descripcion.Trim(),
            FechaCreacion = DateTime.UtcNow,
            Prioridad = PrioridadTicket.Media,
            UsuarioId = userId
        };

        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(
        EditTicketViewModel model,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);

        var ticket = await dbContext.Tickets
            .SingleOrDefaultAsync(item => item.Id == model.Id, cancellationToken);
        if (ticket is null)
        {
            return false;
        }

        ticket.Titulo = model.Titulo.Trim();
        ticket.Descripcion = model.Descripcion.Trim();
        ticket.FechaCreacion = model.FechaCreacion.ToUniversalTime();
        ticket.Prioridad = model.Prioridad;
        ticket.FechaLimite = model.FechaLimite?.ToUniversalTime();
        ticket.AdministradorAsignadoId = model.AdministradorAsignadoId;

        if (!string.IsNullOrWhiteSpace(model.AdministradorAsignadoId))
        {
            var administrator = await userManager.FindByIdAsync(model.AdministradorAsignadoId);
            if (administrator is null || !await userManager.IsInRoleAsync(administrator, "Administrador"))
            {
                return false;
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var ticket = await dbContext.Tickets
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (ticket is null)
        {
            return false;
        }

        dbContext.Tickets.Remove(ticket);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
