using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.CreateOrder;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.DeleteOrder;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.InitPayment;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.PaymentCallback;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.PayOrder;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.UpdateOrderStatus;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Queries.GetOrders;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Queries.GetUserOrders;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;

namespace NeuroBuildPC.StoreService.Api.Controllers;

[Route("api/orders")]
[ApiController]
public class OrdersController(IMediator mediator) : ControllerBase
{

	[HttpPost("{id:guid}/init-payment")]
	public async Task<IActionResult> InitPayment(Guid id)
	{
		try
		{
			var paymentUrl = await mediator.Send(new InitPaymentCommand(id));
			if (string.IsNullOrEmpty(paymentUrl)) return BadRequest("Заказ не найден или уже оплачен.");

			return Ok(new { paymentUrl });
		}
		catch (Exception ex)
		{
			return StatusCode(500, new { message = "Payment Gateway Error", details = ex.Message });
		}
	}

	[HttpPost("webpay-callback")]
	[Consumes("application/x-www-form-urlencoded")]
	public async Task<IActionResult> WebPayCallback([FromForm] IFormCollection form)
	{
		var command = new WebPayCallbackCommand(
			BatchTimestamp: form["batch_timestamp"].ToString(),
			CurrencyId: form["currency_id"].ToString(),
			Amount: form["amount"].ToString(),
			PaymentMethod: form["payment_method"].ToString(),
			OrderId: form["order_id"].ToString(),         
			SiteOrderId: form["site_order_id"].ToString(), 
			TransactionId: form["transaction_id"].ToString(),
			PaymentType: form["payment_type"].ToString(),
			RrCode: form["rr_code"].ToString(),
			Signature: form["wsb_signature"].ToString()
		);

		var result = await mediator.Send(command);

		if (result)
		{
			return Ok("OK");
		}

		return BadRequest("Signature validation failed or order not found");
	}

	[HttpGet("{id:guid}/force-sync-local")]
	public async Task<IActionResult> ForceSyncLocal(Guid id, [FromServices] AppDbContext db)
	{
		var order = await db.Orders.FindAsync(id);
		if (order != null && order.Status == OrderStatus.Pending)
		{
			order.Pay("TEST-LOCAL-TRANSACTION", "WebPay (Local Bypass)");
			await db.SaveChangesAsync();
		}
		return Ok();
	}


	[HttpPost]
	public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto) =>
		Ok(await mediator.Send(new CreateOrderCommand(dto.UserId, dto.BuildId)));

	[HttpGet("user/{userId:guid}")]
	public async Task<IActionResult> GetUserOrders(Guid userId) =>
		Ok(await mediator.Send(new GetUserOrdersQuery(userId)));

	[HttpGet]
	public async Task<IActionResult> GetAllOrders() =>
		Ok(await mediator.Send(new GetOrdersQuery()));

	[HttpPost("{id:guid}/pay")]
	public async Task<IActionResult> PayOrder(Guid id, [FromBody] PayOrderDto dto) =>
		await mediator.Send(new PayOrderCommand(id, dto.UserId, dto.PaymentMethod)) ? Ok() : NotFound();

	[HttpPut("{id:guid}/status")]
	public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusDto dto) =>
		await mediator.Send(new UpdateOrderStatusCommand(id, dto.Status, dto.AdminId)) ? Ok() : NotFound();

	[HttpDelete("{id:guid}")]
	public async Task<IActionResult> DeleteOrder(Guid id)
	{
		var result = await mediator.Send(new DeleteOrderCommand(id));
		return result ? NoContent() : NotFound();
	}
}