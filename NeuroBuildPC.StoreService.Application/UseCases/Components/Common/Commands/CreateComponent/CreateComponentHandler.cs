using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;
using NeuroBuildPC.StoreService.Domain.Common;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.CreateComponent;

public class CreateComponentHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<CreateComponentCommand, ComponentDetailsDto>
{
	public async Task<ComponentDetailsDto> Handle(CreateComponentCommand request, CancellationToken ct)
	{
		var entity = mapper.Map<PcComponent>(request.Dto);

		if (entity is Domain.Components.Cooler cooler && request.Dto is CreateCoolerDto coolerDto)
		{
			var allSockets = await repository.Dictionary.GetAllAsync("sockettypes", true);
			var socketsToAdd = allSockets.Where(s => coolerDto.SupportedSocketIds.Contains(s.Id))
										 .Cast<Domain.Common.Dictionaries.SocketType>()
										 .ToList();
			cooler.UpdateSupportedSockets(socketsToAdd);
		}

		repository.Component.Create(entity);
		await repository.SaveAsync();

		var createdEntity = await repository.Component.GetByIdAsync(entity.Id, false);

		return createdEntity == null
			? throw new Exception("Ошибка при создании компонента: запись не найдена после сохранения.")
			: mapper.Map<ComponentDetailsDto>(createdEntity!);
	}
}
