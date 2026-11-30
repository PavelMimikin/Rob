using Models.Models.EntityIdGenerator;
using Models.Models.Shelving;
using Models.References.Builder;
using Models.References.Shelving;

namespace Models.Utils.Extensions
{
	public static class ShelvingExtensions
	{
		public static ShelvingEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		public static bool HasLootInside(ShelvingModel shelvingModel)
		{
			return false;
		}

		public static bool CheckSpawnLootOnShelvingReplace(ShelvingModel shelvingModel, ShelvingDescription replaceShelvingDescription)
		{
			return false;
		}
	}
}
