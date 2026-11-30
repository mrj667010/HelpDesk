using HelpDesk.Models;

namespace HelpDesk.Services;

public interface ITicketService
{
    Task<IReadOnlyList<TicketListItemViewModel>> GetUserTicketsAsync(string userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<AdminTicketListItemViewModel>> GetAllAsync(CancellationToken cancellationToken);
    Task<EditTicketViewModel?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<AdminUserOptionViewModel>> GetAdministratorsAsync(CancellationToken cancellationToken);
    Task CreateAsync(string userId, CreateTicketViewModel model, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(EditTicketViewModel model, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
