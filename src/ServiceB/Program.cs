var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/api/hello", () => Results.Ok(new
{
    Service = "ServiceB",
    Machine = Environment.MachineName,
    Timestamp = DateTimeOffset.UtcNow
}));

app.Run();
