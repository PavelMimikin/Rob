using System;
using Models.Models.BattleCharacter;
using Models.Models.EntityIdGenerator;
using Models.Models.LaunderingRules;
using Models.Models.MainBuildingModel;
using Models.Models.Plot;
using Models.Models.WorldEntities;
using Models.References;
using Models.References.Builder;
using Models.References.FirstAidCabinet;
using Models.References.Location;
using Models.References.Location.LocationTraders;
using Models.Utils.RealmAssetsValues;

namespace Models.Utils.Extensions.Builder
{
	public static class MainBuildingExtensions
	{
		public static MainBuildingEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		public static LocationMainBuildingDescription BuildLocationDescription(PlotModel plotModel, MainBuildingDescription description, MainBuildingEntityIds entityIds)
		{
			return null;
		}

		public static LocationNpcDescription BuildNpcDescription(LocationMainBuildingDescription locationMainBuildingDescription, MainBuildingEntityIds entityIds)
		{
			return null;
		}

		public static LocationPlanningBoardDescription BuildPlanningBoardDescription(LocationMainBuildingDescription locationMainBuildingDescription, MainBuildingEntityIds entityIds)
		{
			return null;
		}

		public static bool HasBreachedItemWithActiveTimer(IMainBuildingModel mainBuildingModel, long now)
		{
			return false;
		}

		public static bool HasLootEntity(PlotModel plotModel)
		{
			return false;
		}

		public static bool HasLootInside(PlotModel plotModel)
		{
			return false;
		}

		public static ValueTuple<int, int> GetBreachedAndTotalStoragesCounts(IMainBuildingModel mainBuildingModel)
		{
			return default(ValueTuple<int, int>);
		}

		public static int GetAssetsValueAvailableForRaid(IMainBuildingModel mainBuildingModel, WorldEntitiesModel worldEntitiesModel)
		{
			return 0;
		}

		public static void CalculateAssetsValues(RealmAssetsValuesCounter counter, IMainBuildingModel mainBuildingModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public static LaunderingState GetMoneyWorkbenchState(PlotModel plotModel, long now)
		{
			return default(LaunderingState);
		}

		public static void UpdateFirstAidPlayerData(BattleCharacterModel battleCharacterModel, PlotModel plotModel)
		{
		}

		public static void RemoveFirstAidPlayerData(BattleCharacterModel battleCharacterModel, FirstAidCabinetSlotDescription firstAidCabinetSlot)
		{
		}

		public static void AddFirstAidPlayerData(BattleCharacterModel battleCharacterModel, FirstAidCabinetSlotDescription firstAidCabinetSlot)
		{
		}

		public static void ClearFirstAidPlayerData(BattleCharacterModel battleCharacterModel)
		{
		}

		public static bool TryGetDefaultSpawnPoint(PlotModel plotModel, out OrientedPoint spawnPoint)
		{
			spawnPoint = null;
			return false;
		}
	}
}
