var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// MIDDLEWARE - Logging (5pts)
app.Use(async (context, next) =>
{
    Console.WriteLine($"[LOG] {DateTime.Now} - {context.Request.Method} {context.Request.Path}");
    await next();
});

// MIDDLEWARE - Basic Auth check (5pts)
app.Use(async (context, next) =>
{
    // Allow swagger through without auth
    if (context.Request.Path.StartsWithSegments("/swagger"))
    {
        await next();
        return;
    }

    if (!context.Request.Headers.ContainsKey("X-Api-Key") ||
        context.Request.Headers["X-Api-Key"] != "secret123")
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsync("Unauthorized: Missing or invalid API key.");
        return;
    }
    await next();
});

app.MapControllers();
app.Run();