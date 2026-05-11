using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Constants;
using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

namespace NeuroBuildPC.StoreService.Domain.Components;

public class PcCase : PcComponent
{
	public override string ComponentType => ComponentTypes.Case;

	public Guid MaxMotherboardSizeId { get; private set; }
	public FormFactor MaxMotherboardSize { get; private set; }

	public int MaxGpuLengthMm { get; private set; }
	public int MaxCpuCoolerHeightMm { get; private set; }

	protected PcCase() : base() { }

	public PcCase(string name, Manufacturer manufacturer, decimal price, string? imageUrl, string? desc,
		FormFactor maxMoboSize, int maxGpu, int maxCooler) : base(name, manufacturer, price, imageUrl, desc)
	{
		MaxMotherboardSizeId = maxMoboSize.Id;
		MaxMotherboardSize = maxMoboSize;
		MaxGpuLengthMm = maxGpu;
		MaxCpuCoolerHeightMm = maxCooler;
	}

}