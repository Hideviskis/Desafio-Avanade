namespace Shared.Events;

public class VendaConfirmadaEvent
{
    public Guid ProdutoId { get; set; }
    public int Quantidade { get; set; }
}