using Estoque.Api.Data;
using Estoque.Api.Consumers;
using MassTransit;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<EstoqueDbContext>(opt =>
    opt.UseSqlServer(
        builder.Configuration.GetConnectionString("EstoqueDb"),
        sqlOpts => sqlOpts.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorNumbersToAdd: null)));

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<VendaConfirmadaConsumer>();
    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host("rabbitmq", "/", h => { });
        cfg.ReceiveEndpoint("venda-confirmada", e =>
            e.ConfigureConsumer<VendaConfirmadaConsumer>(ctx));
    });
});

builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();
app.Run();