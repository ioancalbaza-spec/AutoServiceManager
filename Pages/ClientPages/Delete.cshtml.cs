
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.ClientPages;

public class DeleteModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public DeleteModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    public Client Client { get; set; } = default!;

    public int VehicleCount { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var client = await _context.Clients
            .FirstOrDefaultAsync(c => c.ID == id.Value);

        if (client is null)
        {
            return NotFound();
        }

        Client = client;

        VehicleCount = await _context.Vehicles
            .CountAsync(v => v.ClientID == Client.ID);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var client = await _context.Clients
            .FirstOrDefaultAsync(c => c.ID == id.Value);

        if (client is null)
        {
            return NotFound();
        }

        Client = client;

        VehicleCount = await _context.Vehicles
            .CountAsync(v => v.ClientID == Client.ID);

        if (VehicleCount > 0)
        {
            return Page();
        }

        _context.Clients.Remove(Client);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
