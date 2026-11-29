using Framework.Replication.Enum;
using Models.References.CargoExchangeWorkbench;

namespace Models.ReferencesProject.Descriptions.CargoExchangeWorkbench;

public static class CargoExchangeWorkbenchUpgradeDescriptions
{
	private static readonly Enum<CargoExchangeWorkbenchUpgradeDescription> _enum;

	public static ReadOnlyEnum<CargoExchangeWorkbenchUpgradeDescription> Enum => null;

	public static CargoExchangeWorkbenchUpgradeDescription Speedup1 { get; }

	public static CargoExchangeWorkbenchUpgradeDescription Speedup2 { get; }

	public static CargoExchangeWorkbenchUpgradeDescription AdditionalSlot1 { get; }

	public static CargoExchangeWorkbenchUpgradeDescription AdditionalSlot2 { get; }

	private static CargoExchangeWorkbenchUpgradeDescription New(string id, CargoExchangeWorkbenchSpeedupUpgradeDescription speedupDescription, CargoExchangeWorkbenchAdditionalSlotUpgradeDescription additionalSlot)
	{
		return null;
	}
}
