using Framework.Replication.Enum;
using Models.References.CargoChargeWorkbench;

namespace Models.ReferencesProject.Descriptions.CargoChargeWorkbench;

public static class CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescriptions
{
	private static readonly Enum<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> _enum;

	public static ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> Enum => null;

	public static CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription UvLamp { get; }

	public static CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription WaterPump { get; }

	public static CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription Fan { get; }

	public static CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription Evaporator { get; }

	public static CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription Refrigerant { get; }

	private static CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription New(string id)
	{
		return null;
	}
}
