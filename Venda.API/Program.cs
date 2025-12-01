using System;
using System.Threading.Tasks;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Refit;
using Vendas.Api.Infraestrutura;
using Vendas.Api.Services;

namespace Vendas.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<VendasDbContext>(opt =>
                opt.UseSqlServer(
                    builder.Configuration.GetConnectionString("VendasDb"),
                    sqlOpts => sqlOpts.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: null)));

            builder.Services.AddMassTransit(x => x.UsingRabbitMq((_, cfg) =>
                cfg.Host("rabbitmq", "/", h => { })));

            builder.Services.AddRefitClient<IEstoqueService>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("http://estoque.api"));

            builder.Services.AddControllers();
            var app = builder.Build();
            app.MapControllers();
            await app.RunAsync();
        }
    }
}