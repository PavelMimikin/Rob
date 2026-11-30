using Models.Models.CompoundWallModel;
using Models.Models.EntityIdGenerator;
using Models.Models.Plot;
using Models.Models.WorldEntities;
using Models.References.Builder;

namespace Models.Utils.Extensions.Builder
{
	public static class CompoundWallExtensions
	{
		public static CompoundWallEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		public static LocationCompoundWallDescription BuildLocationDescription(CompoundWallDescription description, PlotModel plotModel, CompoundWallEntityIds entityIds)
		{
			return null;
		}

		public static bool HasLootEntity(PlotModel plotModel)
		{
			return false;
		}

		public static bool HasLootInside(ICompoundWallModel compoundWallModel)
		{
			return false;
		}

		public static int GetAssetsTotalValue(ICompoundWallModel compoundWallModel, WorldEntitiesModel worldEntitiesModel)
		{
			return 0;
		}
	}
}
