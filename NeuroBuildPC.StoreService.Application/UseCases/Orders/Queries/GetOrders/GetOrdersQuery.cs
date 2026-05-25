using MediatR;
using NeuroBuildPC.StoreService.Domain.Aggregates;

namespace NeuroBuildPC.StoreService.Application.UseCases.Orders.Queries.GetOrders;

public record GetOrdersQuery() : IRequest<IEnumerable<Order>>;
