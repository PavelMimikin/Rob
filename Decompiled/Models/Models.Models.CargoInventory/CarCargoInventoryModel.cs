using Models.Data;
using Models.Models.PrimitiveModel;
using Models.References.Vehicle.Trunk;

namespace Models.Models.CargoInventory;

public class CarCargoInventoryModel : CargoInventoryModel
{
	private readonly int _startSlotsCount;

	private readonly IPrimitiveModel<int> _additionalSlotsCount;

	public override int MaxSlotsCount { get; }

	public override int SlotsCount => 0;

	public CarCargoInventoryModel(CargoInventoryData data, VehicleTrunkInventorySettingsDescription trunkSettings, IPrimitiveModel<int> additionalSlotsCount)
		: base(null)
	{
	}
}
