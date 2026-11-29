using Framework.Core.Identified;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class LaunderingAnalyticsDescription : Identified
{
	public static LaunderingAnalyticsDescription HubLaundering { get; }

	public static LaunderingAnalyticsDescription MoneyWorkbench1 { get; }

	public static LaunderingAnalyticsDescription MoneyWorkbench2 { get; }

	public static LaunderingAnalyticsDescription MoneyWorkbench3 { get; }

	public LaunderingAnalyticsDescription(string id)
		: base(null)
	{
	}
}
