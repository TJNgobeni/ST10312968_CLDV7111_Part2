using EventEase.Data;
using EventEase.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory.Contains("bin")
        ? Directory.GetCurrentDirectory()
        : AppContext.BaseDirectory
});

// ── Services ─────────────────────────────────────────────
builder.Services.AddControllersWithViews();

// Use Azure SQL in production (AZURE_SQL_CONNECTIONSTRING),
// fall back to SQLite for local development.
var connectionString = builder.Configuration.GetConnectionString("AzureSqlConnection")
                    ?? builder.Configuration.GetConnectionString("DefaultConnection");

if (!string.IsNullOrEmpty(builder.Configuration.GetConnectionString("AzureSqlConnection")))
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));
}
else
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlite(connectionString ?? "Data Source=eventease.db"));
}

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// ── Register Azure Storage Services ──────────────────────
builder.Services.AddSingleton<TableStorageService>();
builder.Services.AddSingleton<BlobStorageService>();
builder.Services.AddSingleton<QueueStorageService>();
builder.Services.AddSingleton<FileShareService>();

var app = builder.Build();

// ── Middleware pipeline ───────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ── Auto-apply migrations & seed on startup ───────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate(); // ← applies all pending migrations on startup
}

app.Run();