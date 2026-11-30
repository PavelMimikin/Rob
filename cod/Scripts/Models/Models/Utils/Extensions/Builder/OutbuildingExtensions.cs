using System;
using Models.Models.BattleCharacter;
using Models.Models.EntityIdGenerator;
using Models.Models.Outbuilding;
using Models.Models.Plot;
using Models.Models.WorldEntities;
using Models.References.Builder;
using Models.References.FirstAidCabinet;
using Models.References.Location;
using Models.Utils.RealmAssetsValues;

namespace Models.Utils.Extensions.Builder
{
	public static class OutbuildingExtensions
	{
		public static OutbuildingEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		public static LocationOutbuildingDescription BuildLocationDescription(PlotModel plotModel, OutbuildingSlotDescription outbuildingSlotDescription)
		{
			return null;
		}

		public static bool HasBreachedItemWithActiveTimer(OutbuildingModel outbuildingModel, long now)
		{
			return false;
		}

		public static bool HasLootEntity(PlotModel plotModel, OutbuildingSlotDescription slotDescription)
		{
			return false;
		}

		public static bool HasLootInside(OutbuildingModel outbuildingModel)
		{
			return false;
		}

		public static ValueTuple<int, int> GetBreachedAndTotalStoragesCounts(OutbuildingModel outbuildingModel)
		{
			return default(ValueTuple<int, int>);
		}

		public static int GetAssetsValueAvailableForRaid(OutbuildingModel outbuildingModel, WorldEntitiesModel worldEntitiesModel)
		{
			return 0;
		}

		public static void CalculateAssetsValues(RealmAssetsValuesCounter counter, OutbuildingModel outbuildingModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public static void UpdateFirstAidPlayerData(BattleCharacterModel battleCharacterModel, PlotModel plotModel)
		{
		}

		public static void RemoveFirstAidPlayerData(BattleCharacterModel battleCharacterModel, OutbuildingSlotDescription outbuildingSlot, FirstAidCabinetSlotDescription firstAidCabinetSlot)
		{
		}

		public static void AddFirstAidPlayerData(BattleCharacterModel battleCharacterModel, OutbuildingSlotDescription outbuildingSlot, FirstAidCabinetSlotDescription firstAidCabinetSlot)
		{
		}

		public static void ClearFirstAidPlayerData(BattleCharacterModel battleCharacterModel)
		{
		}

		public static void ClearFirstAidPlayerData(BattleCharacterModel battleCharacterModel, OutbuildingSlotDescription outbuildingSlot)
		{
		}

		public static bool TryGetOutbuildingsSpawnPoint(PlotModel plotModel, out OrientedPoint spawnPoint)
		{
			spawnPoint = null;
			return false;
		}

		public static bool TryGetOutbuildingSpawnPoint(PlotModel plotModel, OutbuildingSlotDescription outbuildingSlot, out OrientedPoint spawnPoint)
		{
			spawnPoint = null;
			return false;
		}
	}
}
