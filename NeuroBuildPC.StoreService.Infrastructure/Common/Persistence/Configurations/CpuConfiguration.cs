using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Configurations;

public class CpuConfiguration : IEntityTypeConfiguration<Cpu>
{
	public void Configure(EntityTypeBuilder<Cpu> builder)
	{
		builder.HasOne(c => c.SocketType)
			.WithMany().HasForeignKey(c => c.SocketTypeId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasOne(c => c.SupportedMemory)
			.WithMany().HasForeignKey(c => c.SupportedMemoryId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}
