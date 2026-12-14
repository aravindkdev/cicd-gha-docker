using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var postgres = builder.Configuration.GetSection("Postgres");
if (postgres["Host"] is { Length: > 0 } host)
{
    var connection = new NpgsqlConnectionStringBuilder
    {
        Host = host,
        Database = postgres["Database"],
        Username = postgres["Username"],
        Password = postgres["Password"],
        Timeout = 2,
        CommandTimeout = 2,
    };
    builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connection.ConnectionString));
}
builder.Services.AddHealthChecks()
    .AddCheck<PostgresHealthCheck>("postgres", timeout: TimeSpan.FromSeconds(4));

// Add CORS
var frontendOrigin = builder.Configuration["FrontendOrigin"] ?? "http://localhost:3000";
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        builder =>
        {
            builder.WithOrigins(frontendOrigin)
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));

app.MapHealthChecks("/health/ready");

app.Run();

public partial class Program;
