/// @file Program.cs
/// @brief Application entry point. Configures services, middleware pipeline, and default routing for the Blood Donation System.
using BloodDonationSystem.BLL;
using BloodDonationSystem.DAL;

var builder = WebApplication.CreateBuilder(args);

// MVC Services
var mvcBuilder = builder.Services.AddControllersWithViews();
if (builder.Environment.IsDevelopment())
	mvcBuilder.AddRazorRuntimeCompilation();

// Session for login state
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
	options.IdleTimeout = TimeSpan.FromMinutes(30);
	options.Cookie.HttpOnly = true;
	options.Cookie.IsEssential = true;
});

// Our custom services (Dependency Injection)
builder.Services.AddSingleton<DatabaseHelper>();
builder.Services.AddScoped<DonorRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<EmergencyRepository>();
builder.Services.AddScoped<DonorService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<EmergencyService>();
builder.Services.AddScoped<HospitalRepository>();
builder.Services.AddScoped<HospitalService>();
builder.Services.AddScoped<PythonRunner>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// Default route -> Login
app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
