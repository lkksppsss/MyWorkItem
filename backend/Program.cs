using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var connectionString = new SqlConnectionStringBuilder(
    builder.Configuration.GetConnectionString("WorkItems")
    ?? throw new InvalidOperationException("Missing ConnectionStrings:WorkItems."))
{
    Password = builder.Configuration["WorkItemsDbPassword"]
        ?? throw new InvalidOperationException("Missing WorkItemsDbPassword.")
};

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/api/health", async Task<IResult> (ILogger<Program> logger, CancellationToken cancellationToken) =>
{
    try
    {
        await using var connection = new SqlConnection(connectionString.ConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT 1";
        await command.ExecuteScalarAsync(cancellationToken);

        return Results.Ok(new DatabaseHealth("connected"));
    }
    catch (SqlException exception)
    {
        logger.LogWarning("WorkItems DB readiness check failed (SQL error {Number}).", exception.Number);
        return Results.Problem(title: "Database connection unavailable", statusCode: 503);
    }
})
.WithName("CheckDatabaseConnection")
.WithSummary("Open the WorkItems SQL Server database and run SELECT 1")
.Produces<DatabaseHealth>()
.ProducesProblem(StatusCodes.Status503ServiceUnavailable);

app.Run();

public sealed record DatabaseHealth(string Database);

