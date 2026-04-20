using Microsoft.OpenApi.Models;
using TransactionHistory.Application.Interfaces;
using TransactionHistory.Application.Services;
using TransactionHistory.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Infrastructure: repositorio concreto de HBase
builder.Services.AddHttpClient<ITransactionRepository, HBaseTransactionRepository>();

// Application: servicio que usa la interface
builder.Services.AddScoped<TransactionService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "Transaction History API",
        Version     = "v1",
        Description = "Registro de transacciones de cuentas sobre Apache HBase"
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Transaction History API v1");
    c.RoutePrefix = "swagger";
});

app.UseAuthorization();
app.MapControllers();
app.Run();