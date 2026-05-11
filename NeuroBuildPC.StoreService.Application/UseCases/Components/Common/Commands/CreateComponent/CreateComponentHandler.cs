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

		repository.Component.Create(entity);
		await repository.SaveAsync();

		var createdEntity = await repository.Component.GetByIdAsync(entity.Id, false);

		return createdEntity == null
			? throw new Exception("Ошибка при создании компонента: запись не найдена после сохранения.")
			: mapper.Map<ComponentDetailsDto>(createdEntity!);
	}
}
