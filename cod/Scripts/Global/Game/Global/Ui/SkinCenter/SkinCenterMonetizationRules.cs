namespace Game.Global.UI.SkinCenter
{
	public static class SkinCenterMonetizationRules
	{
		public static bool IsCoinsLocked
		{
			get
			{
				return false;
			}
		}

		public static bool IsPacksLocked
		{
			get
			{
				return false;
			}
		}

		public static bool IsBattlePassLocked
		{
			get
			{
				return false;
			}
		}

		public static bool IsLocked(SkinCenterNavigationTabs tab)
		{
			return false;
		}
	}
}
