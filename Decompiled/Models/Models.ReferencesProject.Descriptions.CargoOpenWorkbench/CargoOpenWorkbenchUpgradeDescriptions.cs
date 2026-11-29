using Framework.Replication.Enum;
using Models.References.CargoOpenWorkbench;

namespace Models.ReferencesProject.Descriptions.CargoOpenWorkbench;

public static class CargoOpenWorkbenchUpgradeDescriptions
{
	private static readonly Enum<CargoOpenWorkbenchUpgradeDescription> _enum;

	public static ReadOnlyEnum<CargoOpenWorkbenchUpgradeDescription> Enum => null;

	public static CargoOpenWorkbenchUpgradeDescription AdditionalSlot { get; }

	public static CargoOpenWorkbenchUpgradeDescription AdditionalLaboratorySlot { get; }

	public static CargoOpenWorkbenchUpgradeDescription Toolbox1 { get; }

	public static CargoOpenWorkbenchUpgradeDescription CircularSaw1 { get; }

	public static CargoOpenWorkbenchUpgradeDescription PlasmaCutter1 { get; }

	private static CargoOpenWorkbenchUpgradeDescription New(string id, CargoOpenWorkbenchAdditionalSlotUpgradeDescription additionalSlotDescription, CargoOpenWorkbenchSpeedupUpgradeDescription speedupDescription)
	{
		return null;
	}
}
