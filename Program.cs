
using Microsoft.EntityFrameworkCore;
using AutoServiceManager.Data;

var builder = WebApplication.CreateBuilder(args);

// Configurarea conexiunii la baza de date
builder.Services.AddDbContext<AutoServiceManagerContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("AutoServiceManagerContext")
        ?? throw new InvalidOperationException(
            "Connection string 'AutoServiceManagerContext' not found.")));

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 minutes.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
