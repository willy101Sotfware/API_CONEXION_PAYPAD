using Microsoft.EntityFrameworkCore;
using API_CONEXION_PAYPAD.Data;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<PAYPADContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configurar JSON para evitar ciclos
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Add Swagger/OpenAPI services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "API_CONEXION_PAYPAD", Version = "v1" });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
// Redirect root URL to the web interface
app.MapGet("/", () => Results.Redirect("/index.html"));

// Enable Swagger UI in all environments (development and production)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API_CONEXION_PAYPAD v1");
    c.RoutePrefix = "swagger"; // Keep Swagger UI at /swagger route
});

// Serve static files (for the frontend)
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();