
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.ServicePages;

public class DetailsModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public DetailsModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    public Service Service { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var service = await _context.Services
            .Include(s => s.Appointments)
                .ThenInclude(a => a.Vehicle)
            .FirstOrDefaultAsync(s => s.ID == id.Value);

        if (service is null)
        {
            return NotFound();
        }

        Service = service;

        return Page();
    }
}
