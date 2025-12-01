using MassTransit;
using Estoque.Api.Data;
using Microsoft.EntityFrameworkCore;
using Shared.Events;

namespace Estoque.Api.Consumers;

public class VendaConfirmadaConsumer(EstoqueDbContext ctx) : IConsumer<VendaConfirmadaEvent>
{
    public async Task Consume(ConsumeContext<VendaConfirmadaEvent> c)
    {
        var p = await ctx.Produtos.FindAsync(c.Message.ProdutoId);
        if (p is { } && p.QtdEstoque >= c.Message.Quantidade)
        {
            p.QtdEstoque -= c.Message.Quantidade;
            await ctx.SaveChangesAsync();
        }
    }
}