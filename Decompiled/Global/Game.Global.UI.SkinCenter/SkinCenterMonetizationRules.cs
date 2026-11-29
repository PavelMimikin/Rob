namespace Game.Global.UI.SkinCenter;

public static class SkinCenterMonetizationRules
{
	public static bool IsCoinsLocked => false;

	public static bool IsPacksLocked => false;

	public static bool IsBattlePassLocked => false;

	public static bool IsLocked(SkinCenterNavigationTabs tab)
	{
		return false;
	}
}
