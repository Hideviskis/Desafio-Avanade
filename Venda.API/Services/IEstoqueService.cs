using Refit;

namespace Vendas.Api.Services;

public interface IEstoqueService
{
    [Get("/produtos/{id}/disponivel")]
    Task<bool> ProdutoDisponivelAsync(Guid id, [Query] int qtd);
}