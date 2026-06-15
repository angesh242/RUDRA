using Microsoft.EntityFrameworkCore;
using Rudra.Repository;
using Rudra.Repository.Repositories;
using Rudra.Services.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register legacy DbContext used by some existing controllers (keeps compatibility)
builder.Services.AddDbContext<RUDRA.Models.DBContext.ApplicationDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IInvestorRepository, InvestorRepository>();
builder.Services.AddScoped<IInvestorService, InvestorService>();
builder.Services.AddScoped<Rudra.Repository.Repositories.IEmployeeRepository, Rudra.Repository.Repositories.EmployeeRepository>();
builder.Services.AddScoped<Rudra.Services.Services.IEmployeeService, Rudra.Services.Services.EmployeeService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Ensure database schema for ApplicationDbContext exists at startup (creates tables from the model when missing).
// This helps development scenarios where migrations haven't been applied yet and prevents "Invalid object name 'Employees'".
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
