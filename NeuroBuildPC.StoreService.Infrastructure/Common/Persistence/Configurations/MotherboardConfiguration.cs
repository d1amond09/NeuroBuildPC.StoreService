using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Configurations;

public class MotherboardConfiguration : IEntityTypeConfiguration<Motherboard>
{
	public void Configure(EntityTypeBuilder<Motherboard> builder)
	{
		builder.HasOne(m => m.SocketType)
			.WithMany().HasForeignKey(m => m.SocketTypeId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasOne(m => m.FormFactor)
			.WithMany().HasForeignKey(m => m.FormFactorId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasOne(m => m.SupportedMemory)
			.WithMany().HasForeignKey(m => m.SupportedMemoryId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}
