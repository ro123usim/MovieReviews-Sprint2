using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MovieReviews.Data;
using MovieReviews.Services;

var builder = WebApplication.CreateBuilder(args);

// ------------------------
// Add Services
// ------------------------

// Add DbContext with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Add Identity with UI and EF Core stores
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // No email confirmation for dev
})
.AddRoles<IdentityRole>() // Optional if you want roles
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultUI(); // This enables /Identity pages

// Add Controllers with Views and Razor Pages
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Add BlobService for poster uploads
builder.Services.AddScoped(x =>
{
    var connection = builder.Configuration.GetConnectionString("AzureBlobStorage");
    return new BlobService(connection);
});

var app = builder.Build();

// ------------------------
// Configure the HTTP request pipeline
// ------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // Must come BEFORE Authorization
app.UseAuthorization();

// Map MVC controllers
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movies}/{action=Index}/{id?}");

// Map Razor Pages (required for Identity UI)
app.MapRazorPages();

app.Run();