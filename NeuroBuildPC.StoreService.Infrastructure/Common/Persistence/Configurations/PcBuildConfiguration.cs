using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using System.Reflection.Emit;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Configurations;

public class PcBuildConfiguration : IEntityTypeConfiguration<PcBuild>
{
	public void Configure(EntityTypeBuilder<PcBuild> builder)
	{
		builder.ToTable("PcBuilds");
		builder.HasKey(b => b.Id);
		builder.Property(b => b.BuildName).IsRequired().HasMaxLength(byte.MaxValue);

		builder.HasOne(b => b.SelectedCpu).WithMany().OnDelete(DeleteBehavior.SetNull);
		builder.HasOne(b => b.SelectedMotherboard).WithMany().OnDelete(DeleteBehavior.SetNull);
		builder.HasOne(b => b.SelectedGpu).WithMany().OnDelete(DeleteBehavior.SetNull);
		builder.HasOne(b => b.SelectedRam).WithMany().OnDelete(DeleteBehavior.SetNull);
		builder.HasOne(b => b.SelectedPsu).WithMany().OnDelete(DeleteBehavior.SetNull);
		builder.HasOne(b => b.SelectedCase).WithMany().OnDelete(DeleteBehavior.SetNull);
		builder.HasOne(b => b.SelectedCooler).WithMany().OnDelete(DeleteBehavior.SetNull);

		builder.HasMany(b => b.Storages)
			.WithOne()
			.HasForeignKey(ps => ps.PcBuildId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.Navigation(b => b.Storages)
			.UsePropertyAccessMode(PropertyAccessMode.Field);
	}
}