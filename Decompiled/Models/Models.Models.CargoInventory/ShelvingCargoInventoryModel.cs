using Models.Data;
using Models.Models.DescriptionModel;
using Models.References.Shelving;

namespace Models.Models.CargoInventory;

public class ShelvingCargoInventoryModel : CargoInventoryModel
{
	private readonly DescriptionModel<LocationShelvingDescription> _descriptionModel;

	public override int MaxSlotsCount => 0;

	public override int SlotsCount => 0;

	public ShelvingCargoInventoryModel(CargoInventoryData data, DescriptionModel<LocationShelvingDescription> descriptionModel)
		: base(null)
	{
	}

	private int GetSlotsCount()
	{
		return 0;
	}
}
