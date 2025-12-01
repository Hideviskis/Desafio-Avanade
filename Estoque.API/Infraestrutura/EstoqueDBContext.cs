using Microsoft.EntityFrameworkCore;

namespace Estoque.Api.Data;

public class EstoqueDbContext(DbContextOptions<EstoqueDbContext> opts) : DbContext(opts)
{
    public DbSet<Produto> Produtos => Set<Produto>();
}

public class Produto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = default!;
    public int QtdEstoque { get; set; }
}