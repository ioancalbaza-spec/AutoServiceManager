
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Models;

namespace AutoServiceManager.Data
{
    public class AutoServiceManagerContext : DbContext
    {
        public AutoServiceManagerContext(
            DbContextOptions<AutoServiceManagerContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; } = default!;

        public DbSet<Vehicle> Vehicles { get; set; } = default!;

        public DbSet<Service> Services { get; set; } = default!;

        public DbSet<Appointment> Appointments { get; set; } = default!;
    }
}
