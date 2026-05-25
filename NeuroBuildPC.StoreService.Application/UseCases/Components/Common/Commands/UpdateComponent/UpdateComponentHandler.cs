using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.UpdateComponent;

public class UpdateComponentHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<UpdateComponentCommand, bool>
{
	public async Task<bool> Handle(UpdateComponentCommand request, CancellationToken ct)
	{
		var entity = await repository.Component.GetByIdAsync(request.Id, true);

		if (entity == null)
			return false;

		mapper.Map(request.Dto, entity);

		if (entity is Domain.Components.Cooler cooler && request.Dto is UpdateCoolerDto coolerDto)
		{
			var allSockets = await repository.Dictionary.GetAllAsync("sockettypes", true);
			var socketsToAdd = allSockets.Where(s => coolerDto.SupportedSocketIds.Contains(s.Id))
										 .Cast<Domain.Common.Dictionaries.SocketType>()
										 .ToList();
			cooler.UpdateSupportedSockets(socketsToAdd);
		}

		await repository.SaveAsync();

		return true;
	}
}
