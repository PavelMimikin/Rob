using Models.Models.LootObjectModel;
using Models.References.Battle;

namespace Models.Utils.Extensions
{
	public static class TakeLootObjectExtensions
	{
		public static bool CanLoot(ILootObjectModel lootObjectModel, PlayerRoleDescription role)
		{
			return false;
		}
	}
}
