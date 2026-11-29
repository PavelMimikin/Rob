using Framework.Replication.Enum;
using Models.References;
using Models.References.MoneyWorkbench;

namespace Models.ReferencesProject.Descriptions.Plot;

public static class MoneyWorkbenchDescriptions
{
	private static readonly Enum<MoneyWorkbenchDescription> _enum;

	public static ReadOnlyEnum<MoneyWorkbenchDescription> Enum => null;

	public static MoneyWorkbenchDescription MoneyWorkbench1 { get; }

	public static MoneyWorkbenchDescription MoneyWorkbench2 { get; }

	public static MoneyWorkbenchDescription MoneyWorkbench3 { get; }

	private static MoneyWorkbenchDescription New(string id, int maxDirtyCashAmount, int speedupUpgradesCount, LaunderingAnalyticsDescription analyticsSource)
	{
		return null;
	}
}
