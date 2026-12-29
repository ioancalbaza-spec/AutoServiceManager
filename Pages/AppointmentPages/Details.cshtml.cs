
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.AppointmentPages;

public class DetailsModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public DetailsModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    public Appointment Appointment { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var appointment = await _context.Appointments
            .Include(a => a.Vehicle)
                .ThenInclude(v => v!.Client)
            .Include(a => a.Service)
            .FirstOrDefaultAsync(a => a.ID == id.Value);

        if (appointment is null)
        {
            return NotFound();
        }

        Appointment = appointment;

        return Page();
    }
}
