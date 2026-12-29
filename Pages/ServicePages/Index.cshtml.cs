
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.ServicePages;

public class IndexModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public IndexModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    public IList<Service> Service { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Service = await _context.Services
            .Include(s => s.Appointments)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }
}
