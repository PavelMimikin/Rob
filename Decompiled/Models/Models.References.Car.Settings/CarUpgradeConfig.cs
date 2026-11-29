using References.Attributes;

namespace Models.References.Car.Settings;

[BinarySerializable]
public class CarUpgradeConfig
{
	public int MaxAdditionalTrunkCargoSlots { get; }

	public int MaxAdditionalTrunkInventoryLines { get; }

	public CarUpgradeConfig(int maxAdditionalTrunkCargoSlots, int maxAdditionalTrunkInventoryLines)
	{
	}
}
