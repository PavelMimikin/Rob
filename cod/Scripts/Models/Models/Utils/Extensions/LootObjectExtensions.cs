using Models.Models.WorldEntities;

namespace Models.Utils.Extensions
{
	public static class LootObjectExtensions
	{
		public static bool TryGetTakeTime(WorldEntitiesModel worldEntitiesModel, int lootObjectEntityId, out long time)
		{
			time = default(long);
			return false;
		}
	}
}
