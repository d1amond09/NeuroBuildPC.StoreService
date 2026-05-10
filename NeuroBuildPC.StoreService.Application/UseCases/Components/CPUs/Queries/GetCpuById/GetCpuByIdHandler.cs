using AutoMapper;
using MediatR;
using NeuroBuildPC.StoreService.Application.Common.Dtos.Components;
using NeuroBuildPC.StoreService.Application.Common.Interfaces;

namespace NeuroBuildPC.StoreService.Application.UseCases.Components.CPUs.Queries.GetCpuById;

public class GetCpuByIdHandler(IRepositoryManager repository, IMapper mapper)
	: IRequestHandler<GetCpuByIdQuery, CpuDto>
{
	public async Task<CpuDto> Handle(GetCpuByIdQuery request, CancellationToken ct)
	{
		var cpu = await repository.Cpu.GetByIdAsync(request.Id, trackChanges: false);
		return cpu == null 
			? throw new KeyNotFoundException("Процессор не найден") 
			: mapper.Map<CpuDto>(cpu);
	}
}
