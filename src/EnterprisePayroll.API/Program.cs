using EnterprisePayroll.Infrastructure;
using EnterprisePayroll.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// OpenAPI
builder.Services.AddOpenApi();

// Infrastructure and PostgreSQL
builder.Services.AddInfrastructure(builder.Configuration);

// CORS for Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularDevelopment", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Development API documentation
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Middleware
app.UseHttpsRedirection();

app.UseCors("AngularDevelopment");

// Map controllers
app.MapControllers();

// Application health
app.MapGet("/health", () =>
    Results.Ok(new
    {
        status = "Healthy",
        application = "Enterprise Payroll API",
        timestampUtc = DateTime.UtcNow
    }));

// Database health
app.MapGet("/health/database", async (
    ApplicationDbContext dbContext,
    CancellationToken cancellationToken) =>
{
    try
    {
        var connected = await dbContext.Database.CanConnectAsync(
            cancellationToken);

        return connected
            ? Results.Ok(new { status = "Database Connected" })
            : Results.Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Database is unavailable");
    }
    catch (Exception)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status503ServiceUnavailable,
            title: "Database connection failed");
    }
});

app.Run();