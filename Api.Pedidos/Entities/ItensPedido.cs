namespace Api.Pedidos.Entities
{
    public class ItemPedido
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public decimal PrecoUnitario { get; set; }
        public int Quantidade { get; set; }
        public Guid PedidoId { get; set; }

        //Relacionamentos
        public Pedido Pedido { get; set; } = new();
    }
}
