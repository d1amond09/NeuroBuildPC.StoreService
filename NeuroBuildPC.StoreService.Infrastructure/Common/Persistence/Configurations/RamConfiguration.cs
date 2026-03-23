using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Configurations;

public class RamConfiguration : IEntityTypeConfiguration<Ram>
{
	public void Configure(EntityTypeBuilder<Ram> builder)
	{
		builder.HasOne(r => r.MemoryType)
			.WithMany().HasForeignKey(r => r.MemoryTypeId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}
