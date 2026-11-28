namespace Api.Pedidos.Entities
{
    public class Pedido
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Solicitante { get; set; } = string.Empty;
        public DateTime DataHora { get; set; }
        public StatusPedido Status { get; set; } = StatusPedido.Pendente;

        //Relacionamentos
        public List<ItemPedido> ItemPedido { get; set; } = new();
    }
    public enum StatusPedido
    {
        Pendente = 1,
        Confirmado = 2,
        Recusado = 3
    }
}
