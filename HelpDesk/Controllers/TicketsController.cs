using System.Security.Claims;
using HelpDesk.Models;
using HelpDesk.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Controllers;

[Authorize]
public sealed class TicketsController(ITicketService ticketService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var tickets = await ticketService.GetUserTicketsAsync(userId, cancellationToken);
        return View(tickets);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateTicketViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateTicketViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        await ticketService.CreateAsync(userId, model, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> MyTicket(CancellationToken cancellationToken)
    {
        var tickets = await ticketService.GetAllAsync(cancellationToken);
        return View(tickets);
    }

    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var ticket = await ticketService.GetByIdAsync(id, cancellationToken);
        return ticket is null ? NotFound() : View(ticket);
    }

    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var ticket = await ticketService.GetByIdAsync(id, cancellationToken);
        return ticket is null ? NotFound() : View(ticket);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        EditTicketViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.Administradores = await ticketService.GetAdministratorsAsync(cancellationToken);
            return View(model);
        }

        if (!await ticketService.UpdateAsync(model, cancellationToken))
        {
            ModelState.AddModelError(string.Empty, "El administrador seleccionado no es válido.");
            model.Administradores = await ticketService.GetAdministratorsAsync(cancellationToken);
            return View(model);
        }

        return RedirectToAction(nameof(MyTicket));
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await ticketService.DeleteAsync(id, cancellationToken);
        return RedirectToAction(nameof(MyTicket));
    }
}
