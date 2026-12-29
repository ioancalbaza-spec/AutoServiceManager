
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.VehiclePages;

public class IndexModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public IndexModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    public IList<Vehicle> Vehicle { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Vehicle = await _context.Vehicles
            .Include(v => v.Client)
            .OrderBy(v => v.Brand)
            .ThenBy(v => v.Model)
            .ToListAsync();
    }
}
