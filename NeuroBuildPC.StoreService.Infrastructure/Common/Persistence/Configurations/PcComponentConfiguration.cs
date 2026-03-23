using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Constants;
using NeuroBuildPC.StoreService.Domain.Components;
using System.Text.Json;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence.Configurations;

public class PcComponentConfiguration : IEntityTypeConfiguration<PcComponent>
{
	public void Configure(EntityTypeBuilder<PcComponent> builder)
	{
		builder.ToTable("Components");
		builder.HasKey(c => c.Id);
		builder.HasIndex(c => c.Id).IsUnique();
		builder.HasIndex(c => c.Name).IsUnique();
		builder.Ignore(c => c.ComponentType);

		builder.Property(c => c.Name).IsRequired().HasMaxLength(byte.MaxValue);
		builder.Property(c => c.Price).HasColumnType("decimal(18,2)");
		builder.Property(c => c.AdditionalSpecifications)
			.HasField("_additionalSpecifications")
			.HasConversion(
				v => JsonSerializer.Serialize(v ?? new Dictionary<string, string>(), (JsonSerializerOptions?)null),
				v => string.IsNullOrEmpty(v)
					? new Dictionary<string, string>()
					: JsonSerializer.Deserialize<Dictionary<string, string>>(v, (JsonSerializerOptions?)null) ?? new Dictionary<string, string>()
				)
			.HasColumnType("jsonb");

		builder.HasDiscriminator<string>("ComponentKind")
			.HasValue<Cpu>(ComponentTypes.Cpu)
			.HasValue<Motherboard>(ComponentTypes.Motherboard)
			.HasValue<Gpu>(ComponentTypes.Gpu)
			.HasValue<Ram>(ComponentTypes.Ram)
			.HasValue<PowerSupply>(ComponentTypes.Psu)
			.HasValue<PcCase>(ComponentTypes.Case)
			.HasValue<Storage>(ComponentTypes.Storage)
			.HasValue<Cooler>(ComponentTypes.Cooler);

		builder.HasOne(c => c.Manufacturer)
			.WithMany().HasForeignKey(c => c.ManufacturerId)
			.OnDelete(DeleteBehavior.Restrict);

	}
}
