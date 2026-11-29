using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.MoneyWorkbench;

[BinarySerializable]
public class MoneyWorkbenchDescription : MyEnumItem
{
	public int MaxDirtyCashAmount { get; }

	public int SpeedupUpgradesCount { get; }

	public LaunderingAnalyticsDescription AnalyticsSource { get; }

	public MoneyWorkbenchDescription(string id, int index, int maxDirtyCashAmount, int speedupUpgradesCount, LaunderingAnalyticsDescription analyticsSource)
		: base(null, 0)
	{
	}
}
