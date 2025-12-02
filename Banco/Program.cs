using Banco.Repositories;
using Banco.Services;
using ExConsumoAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpClient<DBService>();
builder.Services.AddHttpClient<BancoRepository>();
builder.Services.AddScoped<BancoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
