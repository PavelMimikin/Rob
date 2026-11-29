using Framework.Replication.Enum;
using Models.References.CargoChargeWorkbench;

namespace Models.ReferencesProject.Descriptions.CargoChargeWorkbench;

public static class CargoChargeWorkbenchSpeedupUpgradeSlotDescriptions
{
	private static readonly Enum<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> _enum;

	public static ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> Enum => null;

	public static CargoChargeWorkbenchSpeedupUpgradeSlotDescription UvLamp1 { get; }

	public static CargoChargeWorkbenchSpeedupUpgradeSlotDescription WaterPump1 { get; }

	public static CargoChargeWorkbenchSpeedupUpgradeSlotDescription Fan1 { get; }

	public static CargoChargeWorkbenchSpeedupUpgradeSlotDescription Evaporator1 { get; }

	public static CargoChargeWorkbenchSpeedupUpgradeSlotDescription Refrigerant1 { get; }

	private static CargoChargeWorkbenchSpeedupUpgradeSlotDescription New(string id, CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription slotType)
	{
		return null;
	}
}
