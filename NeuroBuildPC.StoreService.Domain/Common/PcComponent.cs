using NeuroBuildPC.StoreService.Domain.Common.Dictionaries;

namespace NeuroBuildPC.StoreService.Domain.Common;

public abstract class PcComponent : AuditableEntity
{
	private Dictionary<string, string> _additionalSpecifications = [];

	public abstract string ComponentType { get; }
	public Guid ManufacturerId { get; private set; }
	public Manufacturer Manufacturer { get; protected set; }
	public decimal Price { get; protected set; }
	public string? ImageUrl { get; protected set; }
	public string? Description { get; protected set; }

	public int StockQuantity { get; protected set; }
	public bool IsActive { get; protected set; }
	public Dictionary<string, string> AdditionalSpecifications
	{
		get => _additionalSpecifications;
		protected set => _additionalSpecifications = value;
	}

	protected PcComponent() : base() { }

	protected PcComponent(string name, Manufacturer manufacturer, decimal price, string? imageUrl, string? desc) : base()
	{
		if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required");
		if (price < 0) throw new ArgumentException("The price cannot be less than 0");

		Name = name;
		Manufacturer = manufacturer;
		Price = price;
		StockQuantity = 0;
		IsActive = false;
		ImageUrl = imageUrl;
		Description = desc;
	}

	public void UpdatePrice(decimal newPrice, Guid adminId)
	{
		if (newPrice < 0) throw new ArgumentException("The price cannot be less than 0");
		Price = newPrice;
		MarkAsUpdated(adminId);
	}

	public void UpdateDetails(string name, string? desc, string? imageUrl, Guid adminId)
	{
		if (string.IsNullOrEmpty(name)) throw new ArgumentException("New name cannot be empty!");
		Name = name;
		Description = desc;
		ImageUrl = imageUrl;
		MarkAsUpdated(adminId);
	}

	public void SetAdditionalSpecification(string key, string value, Guid adminId)
	{
		if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("The characteristic key cannot be empty");

		_additionalSpecifications[key] = value;
		MarkAsUpdated(adminId);
	}

	public void RemoveAdditionalSpecification(string key, Guid adminId)
	{
		if (_additionalSpecifications.ContainsKey(key))
		{
			_additionalSpecifications.Remove(key);
			MarkAsUpdated(adminId);
		}
	}

	public void AddToStock(int quantity, Guid adminId)
	{
		StockQuantity += quantity;
		if (StockQuantity > 0) IsActive = true;
		MarkAsUpdated(adminId);
	}

	public void RemoveFromStock(int quantity, Guid adminId)
	{
		if (StockQuantity < quantity) throw new InvalidOperationException("Not enough goods");
		StockQuantity -= quantity;
		if (StockQuantity == 0) IsActive = false;
		MarkAsUpdated(adminId);
	}

	public void ToggleActiveStatus(bool isActive, Guid adminId)
	{
		IsActive = isActive;
		MarkAsUpdated(adminId);
	}
}
