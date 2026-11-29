using Models.Data.Settlement;

namespace Models.Models.ClanBonus;

public class ClanBonusModel
{
	private readonly ClanBonusData _data;

	public float LaunderingDirtyCashPerPeriodModifier => 0f;

	public ClanBonusModel(ClanBonusData data)
	{
	}

	public void Set(float launderingDirtyCashPerPeriodModifier)
	{
	}

	public void Clear()
	{
	}
}
