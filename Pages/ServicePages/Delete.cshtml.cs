
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.ServicePages;

public class DeleteModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public DeleteModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    public Service Service { get; set; } = default!;

    public int AppointmentCount { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.ID == id.Value);

        if (service is null)
        {
            return NotFound();
        }

        Service = service;

        AppointmentCount = await _context.Appointments
            .CountAsync(a => a.ServiceID == Service.ID);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.ID == id.Value);

        if (service is null)
        {
            return NotFound();
        }

        Service = service;

        AppointmentCount = await _context.Appointments
            .CountAsync(a => a.ServiceID == Service.ID);

        if (AppointmentCount > 0)
        {
            return Page();
        }

        _context.Services.Remove(Service);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
