using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Configurations;

public class StorageConfiguration : IEntityTypeConfiguration<Storage>
{
	public void Configure(EntityTypeBuilder<Storage> builder)
	{
		builder.HasOne(s => s.StorageType)
			.WithMany().HasForeignKey(s => s.StorageTypeId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}