
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.AppointmentPages;

public class CreateModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public CreateModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Appointment Appointment { get; set; } = default!;

    public IActionResult OnGet()
    {
        Appointment = new Appointment();
        LoadDropdowns();
        return Page();
    }

    private void LoadDropdowns()
    {
        var vehicles = _context.Vehicles
            .OrderBy(v => v.Brand)
            .ThenBy(v => v.Model)
            .Select(v => new
            {
                v.ID,
                DisplayName = v.Brand + " " + v.Model +
                              " (" + v.LicensePlate + ")"
            })
            .ToList();

        ViewData["VehicleID"] = new SelectList(
            vehicles, "ID", "DisplayName");

        var services = _context.Services
            .OrderBy(s => s.Name)
            .ToList();

        ViewData["ServiceID"] = new SelectList(
            services, "ID", "Name");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            LoadDropdowns();
            return Page();
        }

        _context.Appointments.Add(Appointment);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
