using Framework.Replication.Enum;
using Models.References.MoneyWorkbench;

namespace Models.ReferencesProject.Descriptions.Plot;

public static class MoneyWorkbenchUpgradeDescriptions
{
	private static readonly Enum<MoneyWorkbenchUpgradeDescription> _enum;

	public static ReadOnlyEnum<MoneyWorkbenchUpgradeDescription> Enum => null;

	public static MoneyWorkbenchUpgradeDescription Speedup0 { get; }

	public static MoneyWorkbenchUpgradeDescription Speedup1 { get; }

	public static MoneyWorkbenchUpgradeDescription Speedup2 { get; }

	private static MoneyWorkbenchUpgradeDescription New(string id, MoneyWorkbenchSpeedupUpgradeDescription speedupDescription)
	{
		return null;
	}
}
