using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PrimeVideoWeb.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PrimeVideoContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PrimeVideoConnection")));

builder.Services.AddDbContext<ApplicationIdentityContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PrimeVideoIdentity")));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true; 
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationIdentityContext>();
builder.Services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, PrimeVideoWeb.Services.SmtpEmailSender>();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Identity/Account/Login";
    o.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    await PrimeVideoWeb.Security.IdentitySeed.RunAsync(app.Services, app.Configuration);
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();