using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.Common.Dtos;

public record CreateOrderDto(Guid UserId, Guid BuildId);
public record PayOrderDto(Guid UserId, string PaymentMethod);
public record UpdateOrderStatusDto(OrderStatus Status, Guid AdminId);
