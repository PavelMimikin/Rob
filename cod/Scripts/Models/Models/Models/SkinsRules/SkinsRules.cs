namespace Models.Models.SkinsRules
{
	public static class SkinsRules
	{
		private static readonly bool _ignoreSkinsHiddenAttribute;

		public static bool CanInteractWithSkin(bool isHidden)
		{
			return false;
		}

		public static bool CanBuySkin(bool hasPrice, bool isHidden)
		{
			return false;
		}
	}
}
