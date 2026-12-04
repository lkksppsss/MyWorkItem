using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyWorkItemApi.Controllers;
using MyWorkItemApi.Data;
using MyWorkItemApi.Entities;
using MyWorkItemApi.Enums;
using MyWorkItemApi.Repositories;
using MyWorkItemApi.Repositories.Interface;
using MyWorkItemApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "MyWorkItem.Session";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = false;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
    });
builder.Services.AddAuthorization(options =>
    options.AddPolicy(WorkItemsController.ManagementPolicy, policy =>
        policy.RequireRole(nameof(UserRole.Admin), nameof(UserRole.SuperAdmin))));
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IWorkItemRepository, WorkItemRepository>();
builder.Services.AddScoped<LoginService>();
builder.Services.AddScoped<WorkItemService>();

var connectionString = new SqlConnectionStringBuilder(
    builder.Configuration.GetConnectionString("WorkItems")
    ?? throw new InvalidOperationException("Missing ConnectionStrings:WorkItems."));

if (builder.Configuration["WorkItemsDbPassword"] is { } password)
{
    connectionString.Password = password;
}

builder.Services.AddDbContext<WorkItemsDbContext>(options =>
    options.UseSqlServer(connectionString.ConnectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("../openapi/v1.json", "MyWorkItemApi v1"));
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<WorkItemsDbContext>();
    await db.Database.MigrateAsync();
    await DevelopmentUsers.InitializeAsync(scope.ServiceProvider);
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/api/health", async Task<IResult> (
    WorkItemsDbContext db,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    if (await db.Database.CanConnectAsync(cancellationToken))
    {
        return Results.Ok(new DatabaseHealth("connected"));
    }

    cancellationToken.ThrowIfCancellationRequested();
    logger.LogWarning("WorkItems DB readiness check failed.");
    return Results.Problem(title: "Database connection unavailable", statusCode: 503);
})
.WithName("CheckDatabaseConnection")
.WithSummary("Check the WorkItems SQL Server connection")
.Produces<DatabaseHealth>()
.ProducesProblem(StatusCodes.Status503ServiceUnavailable);

app.Run();

public sealed record DatabaseHealth(string Database);
