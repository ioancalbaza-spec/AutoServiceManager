
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.VehiclePages;

public class DetailsModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public DetailsModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    public Vehicle Vehicle { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var vehicle = await _context.Vehicles
            .Include(v => v.Client)
            .FirstOrDefaultAsync(v => v.ID == id);

        if (vehicle is null)
        {
            return NotFound();
        }

        Vehicle = vehicle;

        return Page();
    }
}
