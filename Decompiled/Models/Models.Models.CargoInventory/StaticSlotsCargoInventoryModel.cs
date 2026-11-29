using Models.Data;
using Models.References.CargoInventory;

namespace Models.Models.CargoInventory;

public class StaticSlotsCargoInventoryModel : CargoInventoryModel
{
	private readonly int _slotsCount;

	public override int MaxSlotsCount => 0;

	public override int SlotsCount => 0;

	public StaticSlotsCargoInventoryModel(CargoInventoryData data, CargoInventoryDescription description)
		: base(null)
	{
	}

	public StaticSlotsCargoInventoryModel(CargoInventoryData data, int slotsCount)
		: base(null)
	{
	}
}
