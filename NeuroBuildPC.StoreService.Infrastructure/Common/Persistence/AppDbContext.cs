using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;
using System.Text.Json;

namespace NeuroBuildPC.StoreService.Infrastructure.Common.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
	: DbContext(options)
{
	public DbSet<Manufacturer> Manufacturers { get; set; }
	public DbSet<MemoryType> MemoryTypes { get; set; }
	public DbSet<FormFactor> FormFactors { get; set; }
	public DbSet<SocketType> SocketTypes { get; set; }
	public DbSet<StorageType> StorageTypes { get; set; }
	public DbSet<CoolerType> CoolerTypes { get; set; }
	public DbSet<PcComponent> Components { get; set; }
	public DbSet<PcBuild> PcBuilds { get; set; }
	public DbSet<Order> Orders { get; set; }
	public DbSet<AiConfiguration> AiConfigurations { get; set; }

	public DbSet<PcBuildStorage> PcBuildStorages { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<Manufacturer>().Property(x => x.Name).IsRequired().HasMaxLength(byte.MaxValue);
		modelBuilder.Entity<MemoryType>().Property(x => x.Name).IsRequired().HasMaxLength(byte.MaxValue);
		modelBuilder.Entity<FormFactor>().Property(x => x.Name).IsRequired().HasMaxLength(byte.MaxValue);
		modelBuilder.Entity<SocketType>().Property(x => x.Name).IsRequired().HasMaxLength(byte.MaxValue);
		modelBuilder.Entity<StorageType>().Property(x => x.Name).IsRequired().HasMaxLength(byte.MaxValue);
		modelBuilder.Entity<CoolerType>().Property(x => x.Name).IsRequired().HasMaxLength(byte.MaxValue);
		modelBuilder.Entity<Order>().HasOne(x => x.Build).WithMany().HasForeignKey(x => x.BuildId).OnDelete(DeleteBehavior.Restrict);
		modelBuilder.Entity<PcBuildStorage>()
			.ToTable("BuildStorageItems")
			.HasKey(ps => ps.Id);
		modelBuilder.Entity<PcBuildStorage>()
			.Property(ps => ps.Id)
			.ValueGeneratedOnAdd();

		modelBuilder.Entity<PcBuildStorage>()
			.HasOne(ps => ps.Storage)
			.WithMany()
			.HasForeignKey(ps => ps.StorageId)
			.OnDelete(DeleteBehavior.Restrict);
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
	}

	public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
	{
		foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
		{
			if (entry.State == EntityState.Added)
			{
				entry.Property(x => x.CreatedAt).CurrentValue = DateTime.UtcNow;
			}
			else if (entry.State == EntityState.Modified)
			{
				entry.Property(x => x.UpdatedAt).CurrentValue = DateTime.UtcNow;
			}
		}
		return await base.SaveChangesAsync(ct);
	}
}