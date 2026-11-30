using Models.Inventory.ItemActionsController;
using Models.Inventory.PickupLootObject;
using Models.Models.BattleCharacter;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotsDelays;
using Models.Models.EquipSlotsModel;
using Models.Models.InventoryModel;
using Models.Models.PocketsModel;
using Models.Models.PoliceBadgeRepository;
using Models.References.Cop;

namespace Models.Models.Cop
{
	public static class CopUtils
	{
		private static readonly PickupLootResult _pickupLootResult;

		public static bool IsFreeCopPreset(long now, BattleCharacterModel battleCharacterModel, CopPresetDescription copPresetDescription)
		{
			return false;
		}

		public static CopPresetDescription GetDefaultCopPreset(long now, long realmStartTs)
		{
			return null;
		}

		public static bool IsDefaultCopPreset(CopPresetDescription copPresetDescription)
		{
			return false;
		}

		public static bool IsPresetAvailable(CopPresetDescription copPresetDescription, long now, long realmStartTs)
		{
			return false;
		}

		public static void SetCopPreset(BattleCharacterModel battleCharacterModel, CopPresetDescription copPresetDescription, bool isFree)
		{
		}

		public static void CheckDisconnectTimersAndReturnCopPresetPrice(long layerDisconnectTimerTs, BattleCharacterModel battleCharacterModel, long now, IItemActionsController itemActionsController, IInventoryModel policeBadgeInventory)
		{
		}

		public static void CheckDisconnectTimersAndReturnCopPresetPrice(long layerDisconnectTimerTs, long personalDisconnectTs, long now, CopPresetDescription copPresetDescription, IItemActionsController itemActionsController, IInventoryModel inventoryModel, IPocketsModel pocketsModel, IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmo, EquipSlotsDelaysModel equipSlotsDelays, IInventoryModel policeBadgeInventory, PoliceBadgeRepositoryAmountsModel policeBadgeRepositoryAmountsModel)
		{
		}
	}
}
