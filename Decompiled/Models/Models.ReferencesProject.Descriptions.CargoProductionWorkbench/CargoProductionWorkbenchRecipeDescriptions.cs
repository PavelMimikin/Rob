using Framework.Replication.Enum;
using Models.References.CargoProductionWorkbench;

namespace Models.ReferencesProject.Descriptions.CargoProductionWorkbench;

public static class CargoProductionWorkbenchRecipeDescriptions
{
	private static readonly Enum<CargoProductionWorkbenchRecipeDescription> _enum;

	public static ReadOnlyEnum<CargoProductionWorkbenchRecipeDescription> Enum => null;

	public static CargoProductionWorkbenchRecipeDescription Recipe1 { get; }

	public static CargoProductionWorkbenchRecipeDescription Recipe2 { get; }

	private static CargoProductionWorkbenchRecipeDescription New(string id)
	{
		return null;
	}
}
