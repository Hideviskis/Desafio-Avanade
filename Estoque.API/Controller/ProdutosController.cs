using Estoque.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProdutosController(EstoqueDbContext ctx) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Criar(ProdutoDto dto)
    {
        var p = new Produto { Nome = dto.Nome, QtdEstoque = dto.QtdEstoque };
        ctx.Produtos.Add(p);
        await ctx.SaveChangesAsync();
        return Ok(p);
    }

    [HttpGet("{id}/disponivel")]
    public async Task<bool> Disponivel(Guid id, [FromQuery] int qtd = 1) =>
        await ctx.Produtos.AnyAsync(p => p.Id == id && p.QtdEstoque >= qtd);

    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await ctx.Produtos.ToListAsync());
}

public record ProdutoDto(string Nome, int QtdEstoque);