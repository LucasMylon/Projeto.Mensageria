using Api.Pedidos.Entities;
using Api.Pedidos.Publishers;
using Api.Pedidos.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddScoped(map => new PedidoRepository(connectionString!));

builder.Services.AddScoped(map => new PedidosPublisher(
        builder.Configuration.GetRequiredSection("RabbitMQ")["Hostname"]!,
        int.Parse(builder.Configuration.GetRequiredSection("RabbitMQ")["Port"]!),
        builder.Configuration.GetRequiredSection("RabbitMQ")["Username"]!,
        builder.Configuration.GetRequiredSection("RabbitMQ")["Password"]!,
        builder.Configuration.GetRequiredSection("RabbitMQ")["Queue"]!
    ));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}


app.UseAuthorization();

app.MapControllers();

app.Run();
