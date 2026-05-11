using NeuroBuildPC.StoreService.Domain.Common;
using NeuroBuildPC.StoreService.Domain.Common.Constants;
using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

namespace NeuroBuildPC.StoreService.Domain.Components;

public class PowerSupply : PcComponent
{
	public override string ComponentType => ComponentTypes.Psu;

	public Guid FormFactorId { get; private set; }
	public FormFactor FormFactor { get; private set; }

	public int Wattage { get; private set; }
	public string EfficiencyRating { get; private set; }
	public bool IsModular { get; private set; }

	protected PowerSupply() : base() { }

	public PowerSupply(string name, Manufacturer manufacturer, decimal price, string? imageUrl, string? desc,
		FormFactor formFactor, int wattage, string efficiency, bool isModular) : base(name, manufacturer, price, imageUrl, desc)
	{
		FormFactorId = formFactor.Id;
		FormFactor = formFactor;
		Wattage = wattage;
		EfficiencyRating = efficiency;
		IsModular = isModular;
	}


}
