using AutoMapper;
using MediatR;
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
		await repository.SaveAsync();

		return true;
	}
}
