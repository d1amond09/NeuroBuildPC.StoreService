using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Configurations;

public class CoolerConfiguration : IEntityTypeConfiguration<Cooler>
{
	public void Configure(EntityTypeBuilder<Cooler> builder)
	{
		builder.HasOne(c => c.CoolerType)
			.WithMany().HasForeignKey(c => c.CoolerTypeId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasMany(c => c.SupportedSockets)
			.WithMany()
			.UsingEntity("CoolerSupportedSockets");

		builder.Navigation(c => c.SupportedSockets)
			.UsePropertyAccessMode(PropertyAccessMode.Field);
	}
}