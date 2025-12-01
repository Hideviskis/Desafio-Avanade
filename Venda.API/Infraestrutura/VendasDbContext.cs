using Microsoft.EntityFrameworkCore;

namespace Vendas.Api.Infraestrutura;

public class VendasDbContext(DbContextOptions<VendasDbContext> opts) : DbContext(opts)
{
    public DbSet<Pedido> Pedidos => Set<Pedido>();
}

public class Pedido
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}