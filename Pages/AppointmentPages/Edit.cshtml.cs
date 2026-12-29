
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;
using AutoServiceManager.Data;

namespace AutoServiceManager.Pages.AppointmentPages;

public class EditModel : PageModel
{
    private readonly AutoServiceManagerContext _context;

    public EditModel(AutoServiceManagerContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Appointment Appointment { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.ID == id);

        if (appointment is null)
        {
            return NotFound();
        }

        Appointment = appointment;

        LoadDropdowns(
            Appointment.VehicleID,
            Appointment.ServiceID);

        return Page();
    }

    private void LoadDropdowns(
        int? selectedVehicleId = null,
        int? selectedServiceId = null)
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
            vehicles,
            "ID",
            "DisplayName",
            selectedVehicleId);

        var services = _context.Services
            .OrderBy(s => s.Name)
            .ToList();

        ViewData["ServiceID"] = new SelectList(
            services,
            "ID",
            "Name",
            selectedServiceId);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            LoadDropdowns(
                Appointment.VehicleID,
                Appointment.ServiceID);

            return Page();
        }

        if (!await _context.Vehicles
            .AnyAsync(v => v.ID == Appointment.VehicleID))
        {
            ModelState.AddModelError(
                "Appointment.VehicleID",
                "Selectati un vehicul valid.");
        }

        if (!await _context.Services
            .AnyAsync(s => s.ID == Appointment.ServiceID))
        {
            ModelState.AddModelError(
                "Appointment.ServiceID",
                "Selectati un serviciu valid.");
        }

        if (!ModelState.IsValid)
        {
            LoadDropdowns(
                Appointment.VehicleID,
                Appointment.ServiceID);

            return Page();
        }

        _context.Attach(Appointment).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AppointmentExists(Appointment.ID))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool AppointmentExists(int id)
    {
        return _context.Appointments
            .Any(a => a.ID == id);
    }
}
