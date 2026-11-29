using Framework.Replication.Enum;
using Models.References.CargoChargeWorkbench;

namespace Models.ReferencesProject.Descriptions.CargoChargeWorkbench;

public static class CargoChargeWorkbenchTypeDescriptions
{
	private static readonly Enum<CargoChargeWorkbenchTypeDescription> _enum;

	public static ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> Enum => null;

	public static CargoChargeWorkbenchTypeDescription GardenBed { get; }

	public static CargoChargeWorkbenchTypeDescription LabFreezer { get; }

	private static CargoChargeWorkbenchTypeDescription New(string id)
	{
		return null;
	}
}
