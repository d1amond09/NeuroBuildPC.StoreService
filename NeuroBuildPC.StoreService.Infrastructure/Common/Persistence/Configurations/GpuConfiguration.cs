using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Configurations;

public class GpuConfiguration : IEntityTypeConfiguration<Gpu>
{
	public void Configure(EntityTypeBuilder<Gpu> builder)
	{

	}
}
