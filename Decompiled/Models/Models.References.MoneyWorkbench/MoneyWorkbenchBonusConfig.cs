using References.Attributes;

namespace Models.References.MoneyWorkbench;

[BinarySerializable]
public class MoneyWorkbenchBonusConfig
{
	public MoneyWorkbenchBonusEntry[] BonusPerAmount { get; }

	public int BrokenCablePenaltyPercent { get; }

	public long RepairBrokenCableDuration { get; }

	public MoneyWorkbenchBonusConfig(MoneyWorkbenchBonusEntry[] bonusPerAmount, int brokenCablePenaltyPercent, long repairBrokenCableDuration)
	{
	}
}
