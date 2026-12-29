
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.ClientPages;

public class DetailsModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public DetailsModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    public Client Client { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var client = await _context.Clients
            .Include(c => c.Vehicles)
            .FirstOrDefaultAsync(c => c.ID == id);

        if (client is null)
        {
            return NotFound();
        }

        Client = client;

        return Page();
    }
}
