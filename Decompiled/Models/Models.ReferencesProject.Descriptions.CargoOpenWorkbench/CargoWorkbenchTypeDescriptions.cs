using Framework.Replication.Enum;
using Models.References.CargoOpenWorkbench;

namespace Models.ReferencesProject.Descriptions.CargoOpenWorkbench;

public static class CargoWorkbenchTypeDescriptions
{
	private static readonly Enum<CargoWorkbenchTypeDescription> _enum;

	public static ReadOnlyEnum<CargoWorkbenchTypeDescription> Enum => null;

	public static CargoWorkbenchTypeDescription CommonWorkbench { get; }

	public static CargoWorkbenchTypeDescription LaboratoryWorkbench { get; }

	private static CargoWorkbenchTypeDescription New(string id)
	{
		return null;
	}
}
