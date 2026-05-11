using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Components;

namespace NeuroBuildPC.StoreService.Domain.Aggregates;

public class PcBuild : BaseEntity
{
	public Guid UserId { get; private set; }
	public string BuildName { get; private set; }
	public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

	public Cpu? SelectedCpu { get; private set; }
	public Motherboard? SelectedMotherboard { get; private set; }
	public Gpu? SelectedGpu { get; private set; }
	public Ram? SelectedRam { get; private set; }
	public PowerSupply? SelectedPsu { get; private set; }
	public PcCase? SelectedCase { get; private set; }
	public Cooler? SelectedCooler { get; private set; }

	private readonly List<Storage> _storages = [];

	public PcBuild(Guid userId, string buildName) : base()
	{
		UserId = userId;
		BuildName = string.IsNullOrWhiteSpace(buildName) ? "New build" : buildName;
	}

	protected PcBuild() { }

	public IReadOnlyCollection<Storage> Storages => _storages.AsReadOnly();

	public void RenameBuild(string newName)
	{
		if (!string.IsNullOrWhiteSpace(newName)) BuildName = newName;
	}

	public void SetCpu(Cpu cpu) => SelectedCpu = cpu;
	public void RemoveCpu() => SelectedCpu = null;

	public void SetMotherboard(Motherboard motherboard) => SelectedMotherboard = motherboard;
	public void RemoveMotherboard() => SelectedMotherboard = null;

	public void SetGpu(Gpu gpu) => SelectedGpu = gpu;
	public void RemoveGpu() => SelectedGpu = null;

	public void SetRam(Ram ram) => SelectedRam = ram;
	public void RemoveRam() => SelectedRam = null;

	public void SetPowerSupply(PowerSupply psu) => SelectedPsu = psu;
	public void RemovePowerSupply() => SelectedPsu = null;

	public void SetCase(PcCase pcCase) => SelectedCase = pcCase;
	public void RemoveCase() => SelectedCase = null;

	public void SetCooler(Cooler cooler) => SelectedCooler = cooler;
	public void RemoveCooler() => SelectedCooler = null;

	public void AddStorage(Storage storage)
	{
		if (!_storages.Any(s => s.Id == storage.Id))
			_storages.Add(storage);
	}

	public void RemoveStorage(Guid storageId)
	{
		var storage = _storages.FirstOrDefault(s => s.Id == storageId);
		if (storage != null) _storages.Remove(storage);
	}

	public decimal CalculateTotalPrice()
	{
		decimal total = 0;
		if (SelectedCpu != null) total += SelectedCpu.Price;
		if (SelectedMotherboard != null) total += SelectedMotherboard.Price;
		if (SelectedGpu != null) total += SelectedGpu.Price;
		if (SelectedRam != null) total += SelectedRam.Price;
		if (SelectedPsu != null) total += SelectedPsu.Price;
		if (SelectedCase != null) total += SelectedCase.Price;
		if (SelectedCooler != null) total += SelectedCooler.Price;

		total += _storages.Sum(s => s.Price);
		return total;
	}

	public int CalculateTotalTdp()
	{
		int tdp = 50;
		if (SelectedCpu != null) tdp += SelectedCpu.TdpWattage;
		if (SelectedGpu != null) tdp += SelectedGpu.TdpWattage;
		return tdp;
	}

	public bool IsPhysicallyCompatible()
	{
		if (SelectedCpu != null && SelectedMotherboard != null)
		{
			if (SelectedCpu.SocketTypeId != SelectedMotherboard.SocketTypeId)
				return false; 

			if (SelectedCpu.SupportedMemoryId != SelectedMotherboard.SupportedMemoryId)
				return false;
		}
		return true;
	}

	public IEnumerable<PcComponent> GetAllComponents()
	{
		if (SelectedCpu != null) yield return SelectedCpu;
		if (SelectedMotherboard != null) yield return SelectedMotherboard;
		if (SelectedGpu != null) yield return SelectedGpu;
		if (SelectedRam != null) yield return SelectedRam;
		if (SelectedPsu != null) yield return SelectedPsu;
		if (SelectedCase != null) yield return SelectedCase;
		if (SelectedCooler != null) yield return SelectedCooler;
		foreach (var storage in Storages)
			yield return storage;
	}
}
