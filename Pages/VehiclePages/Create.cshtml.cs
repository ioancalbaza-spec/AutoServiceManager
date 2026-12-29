
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.VehiclePages;

public class CreateModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public CreateModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Vehicle Vehicle { get; set; } = default!;

    public IActionResult OnGet()
    {
        LoadClients();
        return Page();
    }

    private void LoadClients()
    {
        var clients = _context.Clients
            .OrderBy(c => c.Name)
            .ToList();

        ViewData["ClientID"] = new SelectList(
            clients, "ID", "Name");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            LoadClients();
            return Page();
        }

        _context.Vehicles.Add(Vehicle);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
