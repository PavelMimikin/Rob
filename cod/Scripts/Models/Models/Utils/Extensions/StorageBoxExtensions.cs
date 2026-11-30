using Models.Models.EntityIdGenerator;
using Models.Models.StorageBox;
using Models.Models.WorldEntities;
using Models.References.Builder;
using Models.Utils.RealmAssetsValues;

namespace Models.Utils.Extensions
{
	public static class StorageBoxExtensions
	{
		public static void InitStorageBox(StorageBoxModel storageBoxModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public static StorageEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		public static bool HasLootInside(StorageBoxModel model)
		{
			return false;
		}

		public static void CalculateAssetsValues(RealmAssetsValuesCounter counter, StorageBoxModel storageBoxModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public static int GetAssetsValue(StorageBoxModel storageBoxModel, WorldEntitiesModel worldEntitiesModel)
		{
			return 0;
		}
	}
}
