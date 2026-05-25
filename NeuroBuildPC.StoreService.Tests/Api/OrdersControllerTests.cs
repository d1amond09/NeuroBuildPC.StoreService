using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NeuroBuildPC.StoreService.Api.Controllers;
using NeuroBuildPC.StoreService.Application.Common.Dtos;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.CreateOrder;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.DeleteOrder;
using NeuroBuildPC.StoreService.Application.UseCases.Orders.Commands.InitPayment;
using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Tests.Api;

public class OrdersControllerTests
{
	private readonly Mock<IMediator> _mediatorMock;
	private readonly OrdersController _controller;

	public OrdersControllerTests()
	{
		_mediatorMock = new Mock<IMediator>();
		_controller = new OrdersController(_mediatorMock.Object);
	}

	[Fact]
	public async Task CreateOrder_ShouldReturnOk_WithCreatedOrder()
	{
		var dto = new CreateOrderDto(Guid.NewGuid(), Guid.NewGuid());
		var expectedOrder = new Order(dto.UserId, dto.BuildId, 1000m);
		_mediatorMock.Setup(m => m.Send(It.IsAny<CreateOrderCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(expectedOrder);

		var result = await _controller.CreateOrder(dto);

		var okResult = Assert.IsType<OkObjectResult>(result);
		var returnedOrder = Assert.IsType<Order>(okResult.Value);
		Assert.Equal(expectedOrder.UserId, returnedOrder.UserId);
	}

	[Fact]
	public async Task InitPayment_ShouldReturnOk_WithPaymentUrl_WhenSuccessful()
	{
		var orderId = Guid.NewGuid();
		var expectedUrl = "https://paymenturl.com";
		_mediatorMock.Setup(m => m.Send(It.IsAny<InitPaymentCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(expectedUrl);

		var result = await _controller.InitPayment(orderId);

		var okResult = Assert.IsType<OkObjectResult>(result);
		var jsonString = okResult.Value?.ToString();
		Assert.Contains(expectedUrl, jsonString);
	}

	[Fact]
	public async Task InitPayment_ShouldReturnBadRequest_WhenPaymentUrlIsEmpty()
	{
		var orderId = Guid.NewGuid();
		_mediatorMock.Setup(m => m.Send(It.IsAny<InitPaymentCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);

		var result = await _controller.InitPayment(orderId);

		Assert.IsType<BadRequestObjectResult>(result);
	}

	[Fact]
	public async Task DeleteOrder_ShouldReturnNoContent_WhenSuccessful()
	{
		var orderId = Guid.NewGuid();
		_mediatorMock.Setup(m => m.Send(It.IsAny<DeleteOrderCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

		var result = await _controller.DeleteOrder(orderId);

		Assert.IsType<NoContentResult>(result);
	}

	[Fact]
	public async Task DeleteOrder_ShouldReturnNotFound_WhenOrderDoesNotExist()
	{
		var orderId = Guid.NewGuid();
		_mediatorMock.Setup(m => m.Send(It.IsAny<DeleteOrderCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

		var result = await _controller.DeleteOrder(orderId);

		Assert.IsType<NotFoundResult>(result);
	}
}
