using Api.Pedidos.Entities;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Api.Pedidos.Repositories
{
    public class PedidoRepository(string connectionString)
    {
        public async Task CriarPedidoAsync(Pedido pedido)
        {
            //abrindo a conexão com o banco de dados
            await using var conexao = new SqlConnection(connectionString);
            await conexao.OpenAsync();

            //iniciando uma transação no banco de dados
            await using var transacao = await conexao.BeginTransactionAsync();

            try
            {
                var sqlPedido = """
                        INSERT INTO Pedidos (Id, Solicitante, Status)
                        VALUES(@Id, @Solicitante, @Status)
                    """;

                await conexao.ExecuteAsync(sqlPedido, new
                {
                    @Id = pedido.Id,
                    @Solicitante = pedido.Solicitante,
                    @Status = pedido.Status.ToString(),
                }, transaction: transacao);

                var sqlItemPedido = """
                        INSERT INTO ItensPedido(Id, Nome, PrecoUnitario, Quantidade, PedidoId)
                        VALUES(@Id, @Nome, @PrecoUnitario, @Quantidade, @PedidoId)
                    """;

                foreach (var item in pedido.ItemPedido)
                {
                    await conexao.ExecuteAsync(sqlItemPedido, new
                    {
                        @Id = item.Id,
                        @Nome = item.Nome,
                        @PrecoUnitario = item.PrecoUnitario,
                        @Quantidade = item.Quantidade,
                        @PedidoId = pedido.Id //chave estrangeira
                    }, transaction: transacao);
                }

                await transacao.CommitAsync(); //executar a transação
            }
            catch
            {
                await transacao.RollbackAsync(); //desfazer a transaação no banco
                throw; //retornar o erro
            }
        }

        public async Task AlterarStatusAsync(Guid id, StatusPedido status)
        {
            //abrindo a conexão com o banco de dados
            await using var conexao = new SqlConnection(connectionString);
            await conexao.OpenAsync();

            var sql = """
                    UPDATE Pedidos SET Status = @Status
                    WHERE Id = @Id
                """;

            await conexao.ExecuteAsync(sql, new
            {
                @Status = status.ToString(),
                @Id = id
            });
        }

        public async Task<Pedido?> ObterPorIdAsync(Guid id)
        {
            const string sql = """
                SELECT Id, Solicitante, Status
                FROM Pedidos
                WHERE Id = @Id;

                SELECT Id, Nome, PrecoUnitario, Quantidade, PedidoId
                FROM ItensPedido
                WHERE PedidoId = @Id;
                """;

            await using var conexao = new SqlConnection(connectionString);
            await conexao.OpenAsync();

            using var resultado = await conexao.QueryMultipleAsync(sql, new { Id = id });

            var pedido = await resultado.ReadSingleOrDefaultAsync<Pedido>();

            if (pedido is null)
                return null;

            pedido.ItemPedido = (await resultado.ReadAsync<ItemPedido>()).ToList();

            return pedido;
        }
    }
}