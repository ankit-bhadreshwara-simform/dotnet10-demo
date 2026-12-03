using System.Text.Json.Serialization;
using DotNET10Goal.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddOpenApi();
builder.Services.AddSingleton<SqlLog>();

var conn = builder.Configuration.GetConnectionString("Default");

builder.Services.AddDbContext<AppDbContext>((sp, options) =>
{
    options.UseSqlServer(conn, sql => sql.MaxBatchSize(100))
        .AddInterceptors(sp.GetRequiredService<SqlLog>())
        .UseAsyncSeeding(Seed.Run);

    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
        options.EnableDetailedErrors();
    }
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/openapi/v1.json", "DotNET 10 Goal");
    });
}

app.MapControllers();
app.Run();
