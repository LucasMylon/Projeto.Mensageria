using Api.Pedidos.Entities;
using RabbitMQ.Client;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace Api.Pedidos.Publishers
{
    public class PedidosPublisher(
            string hostname, int port, string username, string password, string queue
        )
    {
        public async Task PublicarPedidoAsync(PedidoConfirmado pedidoConfirmado)
        {
            var factory = new ConnectionFactory
            {
                HostName = hostname,
                Port = port,
                UserName = username,
                Password = password
            };

            await using var conexao = await factory.CreateConnectionAsync();

            await using (var canal = await conexao.CreateChannelAsync(new CreateChannelOptions(
                            publisherConfirmationsEnabled: true,
                            publisherConfirmationTrackingEnabled: true)))
            {
                await canal.QueueDeclareAsync(queue, durable: true, exclusive: false, autoDelete: false);

                await canal.BasicPublishAsync(
                    exchange: "",
                    routingKey: queue,
                    mandatory: true,
                    basicProperties: new BasicProperties
                    {
                        ContentType = "application/json",
                        Persistent = true
                    },
                    body: JsonSerializer.SerializeToUtf8Bytes(pedidoConfirmado));
            }
        }
    }

    public record PedidoConfirmado(
        Guid id,
        string solicitante,
        string email,
        List<ItemPedidoConfirmado> itens
        );

    public record ItemPedidoConfirmado(
        Guid id,
        string nome,
        decimal valorUnitario,
        int quantidade
        );
}
