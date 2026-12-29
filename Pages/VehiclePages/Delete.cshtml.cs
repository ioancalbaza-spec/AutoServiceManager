
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.VehiclePages;

public class DeleteModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public DeleteModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    public Vehicle Vehicle { get; set; } = default!;

    public bool HasAppointments { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var vehicle = await _context.Vehicles
            .Include(v => v.Client)
            .FirstOrDefaultAsync(v => v.ID == id.Value);

        if (vehicle is null)
        {
            return NotFound();
        }

        Vehicle = vehicle;

        HasAppointments = await _context.Appointments
            .AnyAsync(a => a.VehicleID == Vehicle.ID);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var vehicle = await _context.Vehicles
            .Include(v => v.Client)
            .FirstOrDefaultAsync(v => v.ID == id.Value);

        if (vehicle is null)
        {
            return NotFound();
        }

        Vehicle = vehicle;

        HasAppointments = await _context.Appointments
            .AnyAsync(a => a.VehicleID == Vehicle.ID);

        if (HasAppointments)
        {
            return Page();
        }

        _context.Vehicles.Remove(Vehicle);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
