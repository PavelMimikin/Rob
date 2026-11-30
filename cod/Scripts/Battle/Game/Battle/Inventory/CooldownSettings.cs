using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public static class CooldownSettings
	{
		private const long CooldownInsignificanceThreshold = 1500L;

		public static bool IsCooldownSignificant(UsableItemDescription item)
		{
			return false;
		}

		public static bool IsCooldownSignificant(ThrowableItemDescription item)
		{
			return false;
		}
	}
}
