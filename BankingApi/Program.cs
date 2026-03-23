using BankingApi.Data;
using BankingApi.Services;

// ─────────────────────────────────────────────────────────────────────────────
// Banking Management System — Web API Backend
// Runs inside Docker on port 5000.
// DB path resolved from DB_PATH env var (Docker) or local bin directory.
// ─────────────────────────────────────────────────────────────────────────────

var builder = WebApplication.CreateBuilder(args);

// ── Services ──────────────────────────────────────────────────────────────────
builder.Services.AddControllers();

// Register BankingService as scoped (one per request)
builder.Services.AddScoped<BankingService>();

// Swagger UI — accessible at /swagger when running locally
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "Banking Management System API",
        Version     = "v3.0",
        Description = "REST API backend for the Banking Management System. " +
                      "Runs inside Docker; WinForms frontend calls these endpoints."
    });
});

// CORS — allow the WinForms app (localhost) to call the API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// ── Build app ─────────────────────────────────────────────────────────────────
var app = builder.Build();

// Initialise the SQLite database + apply schema on startup
using (var scope = app.Services.CreateScope())
{
    try
    {
        using var ctx = new BankingDbContext();
        ctx.Database.EnsureCreated();
        Console.WriteLine($"[DB] Database ready.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[DB ERROR] {ex.Message}");
    }
}

// ── Middleware ────────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Banking API v3.0");
        c.RoutePrefix = "swagger";   // Access at /swagger
    });
}

app.UseCors("AllowAll");
app.MapControllers();

// Print startup info
var port = Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? "http://+:5000";
Console.WriteLine($"[API] Banking API started on {port}");
Console.WriteLine($"[API] Swagger UI: http://localhost:5000/swagger");
Console.WriteLine($"[API] Health check: http://localhost:5000/api/health");

app.Run();
