using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Configurations;

public class PcCaseConfiguration : IEntityTypeConfiguration<PcCase>
{
	public void Configure(EntityTypeBuilder<PcCase> builder)
	{
		builder.HasOne(c => c.MaxMotherboardSize)
			.WithMany().HasForeignKey(c => c.MaxMotherboardSizeId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}