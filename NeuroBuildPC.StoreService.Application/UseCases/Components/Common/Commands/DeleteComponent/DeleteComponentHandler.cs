using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.Common.Commands.DeleteComponent;

public class DeleteComponentHandler(IRepositoryManager repository) : IRequestHandler<DeleteComponentCommand, bool>
{
	public async Task<bool> Handle(DeleteComponentCommand request, CancellationToken ct)
	{
		var component = await repository.Component.GetByIdAsync(request.Id, trackChanges: false);

		if (component == null) return false;

		repository.Component.Delete(component);
		await repository.SaveAsync();

		return true;
	}
}
