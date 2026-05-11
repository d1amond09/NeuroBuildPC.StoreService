using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Constants;
using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

namespace NeuroBuildPC.StoreService.Domain.Components;

public class Gpu : PcComponent
{
	public override string ComponentType => ComponentTypes.Gpu;

	public string GpuChipset { get; private set; }
	public int VideoMemoryGB { get; private set; }
	public int LengthMm { get; private set; }
	public int TdpWattage { get; private set; }
	public int RecommendedPsuWattage { get; private set; }

	protected Gpu() : base() { }

	public Gpu(string name, Manufacturer manufacturer, decimal price, string? imageUrl, string? desc,
		string chipset, int vram, int length, int tdp, int recPsu) : base(name, manufacturer, price, imageUrl, desc)
	{
		GpuChipset = chipset;
		VideoMemoryGB = vram;
		LengthMm = length;
		TdpWattage = tdp;
		RecommendedPsuWattage = recPsu;
	}
}
