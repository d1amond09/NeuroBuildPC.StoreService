using NeuroBuildPC.StoreService.Domain.Aggregates;
using NeuroBuildPC.StoreService.Domain.Components;
using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

namespace NeuroBuildPC.StoreService.Tests;

public class PcBuildTests
{
	[Fact]
	public void CalculateTotalPrice_ShouldIncludeAllSelectedComponentsAndMultipleStorages()
	{
		var build = new PcBuild(Guid.NewGuid(), "Gaming PC");

		var m1 = new Manufacturer("AMD");
		var s1 = new SocketType("AM5");
		var mt1 = new MemoryType("DDR5");
		var cpu = new Cpu("Ryzen 5 7600", m1, 300.00m, null, null, s1, mt1, 6, 12, 3.8m, 65, true);

		var st1 = new StorageType("NVMe");
		var storage1 = new Storage("Samsung 980 Pro 1TB", m1, 100.00m, null, null, st1, 1000, 7000);
		var storage2 = new Storage("Crucial P3 2TB", m1, 120.00m, null, null, st1, 2000, 3500);

		build.SetCpu(cpu);
		build.AddStorage(storage1);
		build.AddStorage(storage2);

		var expectedTotal = 300.00m + 100.00m + 120.00m;
		Assert.Equal(expectedTotal, build.CalculateTotalPrice());
	}

	[Fact]
	public void CalculateTotalPrice_ShouldHandleDuplicateStoragesCorrectly()
	{
		var build = new PcBuild(Guid.NewGuid(), "Dual SSD PC");
		var m1 = new Manufacturer("Samsung");
		var st1 = new StorageType("NVMe");
		var storage = new Storage("Samsung 990 Pro 2TB", m1, 200.00m, null, null, st1, 2000, 7450);

		build.AddStorage(storage);
		build.AddStorage(storage);

		Assert.Equal(2, build.Storages.Count);
		Assert.Equal(400.00m, build.CalculateTotalPrice());
	}

	[Fact]
	public void RemoveStorage_ShouldRemoveOnlyOneInstanceOfDuplicateStorage()
	{
		var build = new PcBuild(Guid.NewGuid(), "Test PC");
		var m1 = new Manufacturer("Crucial");
		var st1 = new StorageType("SATA");
		var storage = new Storage("Crucial MX500", m1, 80.00m, null, null, st1, 1000, 560);

		build.AddStorage(storage);
		build.AddStorage(storage);
		build.RemoveStorage(storage.Id);

		Assert.Single(build.Storages);
		Assert.Equal(80.00m, build.CalculateTotalPrice());
	}

	[Fact]
	public void MarkAsOrdered_ShouldSetIsOrderedToTrue()
	{
		var build = new PcBuild(Guid.NewGuid(), "Test PC");
		build.MarkAsOrdered();
		Assert.True(build.IsOrdered);
	}

	[Fact]
	public void RestoreFromOrder_ShouldSetIsOrderedToFalse()
	{
		var build = new PcBuild(Guid.NewGuid(), "Test PC");
		build.MarkAsOrdered();
		build.RestoreFromOrder();
		Assert.False(build.IsOrdered);
	}
}
