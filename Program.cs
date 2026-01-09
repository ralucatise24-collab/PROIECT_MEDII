using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PROIECT_MEDII.Data;
using PROIECT_MEDII.Areas.Identity.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PROIECT_MEDIIContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PROIECT_MEDIIContext")
    ?? throw new InvalidOperationException("Connection string 'PROIECT_MEDIIContext' not found.")));

builder.Services.AddDbContext<PROIECT_MEDIIIdentityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PROIECT_MEDIIContext")));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<PROIECT_MEDIIIdentityContext>();

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Programari");
    options.Conventions.AllowAnonymousToPage("/Programari/Index");
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Admin", "User" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
