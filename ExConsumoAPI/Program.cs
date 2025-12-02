using ExConsumoAPI.Data;
using ExConsumoAPI.Repositories;
using ExConsumoAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<DBService>();
builder.Services.AddScoped<BancoRepository>();
builder.Services.AddScoped<ConnectionDB>();
builder.Services.AddHttpClient<ExConsumoAPI.Services.DBService>(client =>
{
    client.BaseAddress = new Uri("https://dragonball-api.com/api/characters/");
});
builder.Services.AddHttpClient<DBService>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
