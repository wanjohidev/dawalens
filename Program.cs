using dawalens.Data;
using dawalens.Interfaces;
using dawalens.Repositories;
using dawalens.Services;
using Microsoft.EntityFrameworkCore;
using Resend;

var builder = WebApplication.CreateBuilder(args);

var config = builder.Configuration;

builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlite(config.GetConnectionString("DefaultConnection"))
);

builder.Services.AddResend(options =>
{
   options.ApiToken = config["Resend:ApiKey"]!; 
}); 

builder.Services.AddScoped<ICacheInterface, CacheRepository>();

builder.Services.AddScoped<DrugService>();
builder.Services.AddScoped<pdfService>();
builder.Services.AddScoped<ResendEmailService>();

builder.Services.AddHttpClient();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

// === Health Endpoint ===
// Useful check if API is alive
app.MapGet("/health", () => Results.Ok(new
{
    Application = "DawaLens",
    Status = "Running",
    Environent = app.Environment.EnvironmentName,
    Time = DateTime.Now
}
));

app.Run();