
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.VehiclePages;

public class EditModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public EditModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Vehicle Vehicle { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(v => v.ID == id);

        if (vehicle is null)
        {
            return NotFound();
        }

        Vehicle = vehicle;

        LoadClients(Vehicle.ClientID);

        return Page();
    }

    private void LoadClients(int? selectedClientId = null)
    {
        var clients = _context.Clients
            .OrderBy(c => c.Name)
            .ToList();

        ViewData["ClientID"] = new SelectList(
            clients, "ID", "Name", selectedClientId);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            LoadClients(Vehicle.ClientID);
            return Page();
        }

        if (!await _context.Clients.AnyAsync(c => c.ID == Vehicle.ClientID))
        {
            ModelState.AddModelError(
                "Vehicle.ClientID",
                "Selectati un client valid.");

            LoadClients(Vehicle.ClientID);
            return Page();
        }

        _context.Attach(Vehicle).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!VehicleExists(Vehicle.ID))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool VehicleExists(int id)
    {
        return _context.Vehicles.Any(v => v.ID == id);
    }
}
