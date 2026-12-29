
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.AppointmentPages;

public class IndexModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public IndexModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    public IList<Appointment> Appointment { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Appointment = await _context.Appointments
            .Include(a => a.Vehicle)
            .Include(a => a.Service)
            .OrderBy(a => a.AppointmentDate)
            .ToListAsync();
    }
}
