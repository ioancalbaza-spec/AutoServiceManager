
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.ClientPages;

public class IndexModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public IndexModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    public IList<Client> Client { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Client = await _context.Clients
            .Include(c => c.Vehicles)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}
