using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Shared.Events;
using Vendas.Api.Infraestrutura;
using Vendas.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace Vendas.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class PedidosController(
    VendasDbContext ctx,
    IEstoqueService estoque,
    IPublishEndpoint bus) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Criar(PedidoDto dto)
    {
        if (!await estoque.ProdutoDisponivelAsync(dto.ProdutoId, dto.Quantidade))
            return BadRequest("Sem estoque.");

        var p = new Pedido { ProdutoId = dto.ProdutoId, Quantidade = dto.Quantidade };
        ctx.Pedidos.Add(p);
        await ctx.SaveChangesAsync();

        await bus.Publish(new VendaConfirmadaEvent
        {
            ProdutoId = dto.ProdutoId,
            Quantidade = dto.Quantidade
        });

        return Ok(p);
    }

    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await ctx.Pedidos.ToListAsync());
}

public record PedidoDto(Guid ProdutoId, int Quantidade);