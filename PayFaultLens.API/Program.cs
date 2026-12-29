using PayFaultLens.API.Interfaces;
using PayFaultLens.API.Services;
using Microsoft.EntityFrameworkCore;
using PayFaultLens.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IPaymentIncidentService, PaymentIncidentService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.AddOpenApi();


var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
    .GetRequiredService<AppDbContext>();

    await DemoDataSeeder.SeedAsync(context);

    var count = await context.PaymentIncidents.CountAsync();

    Console.WriteLine($"SQLite incident count: {count}");
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
