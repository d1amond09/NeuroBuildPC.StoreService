using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Configurations;

public class PowerSupplyConfiguration : IEntityTypeConfiguration<PowerSupply>
{
	public void Configure(EntityTypeBuilder<PowerSupply> builder)
	{
		builder.HasOne(p => p.FormFactor)
			.WithMany().HasForeignKey(p => p.FormFactorId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}