using Api.Pedidos.Entities;
using Api.Pedidos.Publishers;
using Api.Pedidos.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Pedidos.Controllers
{
    [Route("api/v1/pedidos")]
    [ApiController]
    public class PedidosController(PedidoRepository pedidoRepository, PedidosPublisher pedidosPublisher) : ControllerBase
    {
        [HttpPost("criar")]
        public async Task<IActionResult> CriarAsync([FromBody] CriarPedidoRequest request)
        {
            var pedido = new Pedido
            {
                Solicitante = request.solicitante,
                Status = StatusPedido.Pendente
            };

            foreach (var item in request.itens)
            {
                pedido.ItemPedido.Add(new ItemPedido
                {
                    Nome = item.nome,
                    PrecoUnitario = item.precoUnitario,
                    Quantidade = item.quantidade,
                    PedidoId = pedido.Id
                });
            }

            //salvar no banco de dados
            await pedidoRepository.CriarPedidoAsync(pedido);

            //retornar status HTTP 201 CREATED
            return StatusCode(201, new
            {
                mensagem = "Pedido criado com sucesso;",
                id = pedido.Id,
                dataHora = pedido.DataHora,
                status = pedido.Status.ToString(),
                pedido = request
            });
        }

        [HttpPatch("confirmar/{id}")]
        public async Task<IActionResult> ConfirmarAsync(Guid id, [FromQuery] string email)
        {
            var pedido = await pedidoRepository.ObterPorIdAsync(id);
            if (pedido == null)
                return NotFound(new { mensagem = "Pedido não encontrado." });

            await pedidoRepository.AlterarStatusAsync(id, StatusPedido.Confirmado);

            //Enviando o pedido para a fila (para ser faturado)
            var itensPedidoConfirmado = new List<ItemPedidoConfirmado>();
            foreach (var item in pedido.ItemPedido)
            {
                itensPedidoConfirmado.Add(new ItemPedidoConfirmado(item.Id, item.Nome, item.PrecoUnitario, item.Quantidade));
            }

            var pedidoConfirmado = new PedidoConfirmado(pedido.Id, pedido.Solicitante, email, itensPedidoConfirmado);

            await pedidosPublisher.PublicarPedidoAsync(pedidoConfirmado);

            return Ok(new
            {
                mensagem = "Pedido confirmado com sucesso. O pedido foi enviado para ser faturado.",
                
                pedidoConfirmado
            });
        }
    }

    #region Records

    public record CriarPedidoRequest(
            string solicitante,
            List<ItemPedidoRequest> itens
        );

    public record ItemPedidoRequest(
            string nome,
            decimal precoUnitario,
            int quantidade
        );

    #endregion
}
