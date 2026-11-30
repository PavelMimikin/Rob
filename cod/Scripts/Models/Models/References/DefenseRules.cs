using Models.Data.Settlement;
using Models.Models.DefenseBlock;
using Models.Models.IPartyMemberAccessModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.Plot;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldEntities;
using Models.References.Location.LocationTraders;

namespace Models.References
{
	public static class DefenseRules
	{
		public static bool TryGetDecoderItemSlot(IInventoryModel inventoryModel, out IInventorySlotModel slot)
		{
			slot = null;
			return false;
		}

		public static bool CanRaidDefenseBlock(int characterId, DefenseBlockPublicModel defenseBlockPublicModel, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel parties)
		{
			return false;
		}

		public static bool CanRepairDefenseBlock(long now, int characterId, DefenseBlockPublicModel defenseBlockPublicModel, WorldEntitiesModel worldEntitiesModel, ISettlementHelperModel settlementHelperModel)
		{
			return false;
		}

		public static bool HasAccessToPlot(int characterId, int plotObjectId, PlotSlotDescription plotSlotDescription, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel)
		{
			return false;
		}

		public static bool HasAccessToSettlementLocationEntity(int characterId, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel)
		{
			return false;
		}

		public static bool HasAccessToEntityDueToRaided(int entityId, WorldEntitiesModel worldEntitiesModel)
		{
			return false;
		}

		public static bool TryGetDefenseBlockPublicModelByEntity(int entityId, WorldEntitiesModel worldEntitiesModel, out DefenseBlockPublicModel defenseBlockPublicModel)
		{
			defenseBlockPublicModel = null;
			return false;
		}

		public static bool IsAnyBuildingOnRaidLock(long now, PlotModel plotModel)
		{
			return false;
		}

		public static bool IsPlotLaptopLockedByRaid(long now, int traderEntityId, NPCDescription description, WorldEntitiesModel worldEntitiesModel)
		{
			return false;
		}

		public static bool IsEntityOnRaidLockPlot(long now, int entityId, WorldEntitiesModel worldEntitiesModel)
		{
			return false;
		}

		public static bool TryGetRaidLockEndTs(long now, PlotModel plotModel, out long raidLockEndTs)
		{
			raidLockEndTs = default(long);
			return false;
		}

		public static bool TryGetRaidLockEndTs(long now, SettlementPlotCommonPartData commonPartData, SettlementPlotDatabasePartData databasePartData, out long raidLockEndTs)
		{
			raidLockEndTs = default(long);
			return false;
		}

		public static bool IsRaidLockActive(long now, DefenseBlockPublicModel defenseBlockPublicModel)
		{
			return false;
		}

		public static bool IsRaidLockActive(long now, long raidLockTs)
		{
			return false;
		}
	}
}
