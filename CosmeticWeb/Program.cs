using CosmeticWeb.Data;
using CosmeticWeb.Seeders;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => {
    
    options.Password.RequireDigit = true;            
    options.Password.RequireLowercase = true;       
    options.Password.RequireUppercase = true;        
    options.Password.RequireNonAlphanumeric = true;  
    options.Password.RequiredLength = 8;


    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromHours(24); 
    options.Lockout.MaxFailedAccessAttempts = 3;                    
    options.Lockout.AllowedForNewUsers = true;


    options.User.RequireUniqueEmail = true;

    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders(); 

builder.Services.AddControllersWithViews();

builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddMemoryCache();
builder.Services.AddSession();

builder.Services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, CosmeticWeb.Services.EmailSender>(); 

var app = builder.Build();

await UserSeeds.SeedUsersAndRolesAsync(app, builder.Configuration);

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();


app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "produktet_detaje",
    pattern: "produkti/{id}",
    defaults: new { controller = "Products", action = "Details" });


app.MapControllerRoute(
    name: "kontakti",
    pattern: "na-kontaktoni",
    defaults: new { controller = "Home", action = "ContactUs" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
