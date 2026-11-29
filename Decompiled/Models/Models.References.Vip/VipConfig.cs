using References.Attributes;

namespace Models.References.Vip;

[BinarySerializable]
public class VipConfig
{
	public int LaunderingSpeedBonusPercent { get; }

	public int CopRewardBonusPercent { get; }

	public int PrisonConversionValueBonusPercent { get; }

	public int MoneyStashExtraLinesCount { get; }

	public VipConfig(int launderingSpeedBonusPercent, int copRewardBonusPercent, int prisonConversionValueBonusPercent, int moneyStashExtraLinesCount)
	{
	}
}
