namespace Models.Models.LaunderingRules;

public struct MoneyWorkbenchLaunderingBonuses(float dirtyCashPerPeriodModifier, long vipEndTs)
{
	public float DirtyCashPerPeriodModifier { get; set; } = 0f;

	public long VipEndTs { get; set; } = 0L;
}
