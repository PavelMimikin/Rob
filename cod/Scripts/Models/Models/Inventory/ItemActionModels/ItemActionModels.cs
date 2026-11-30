using System;
using Models.Inventory.ItemActionModel;
using Models.Models.BattleCharacter;
using Models.Models.InventoryModel;
using Models.Models.WorldEntities;
using Models.References.Inventory;

namespace Models.Inventory.ItemActionModels
{
	public class ItemActionModels : IItemActionModels
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		public ItemActionModels(WorldEntitiesModel worldEntitiesModel)
		{
		}

		public bool TryBuildModel(BattleCharacterModel model, InventorySlotDescription slot, out IItemActionModel itemActionModel)
		{
			itemActionModel = null;
			return false;
		}

		public bool TryBuildModel(BattleCharacterModel model, EquipSlotDescription slot, out IItemActionModel itemActionModel)
		{
			itemActionModel = null;
			return false;
		}

		public bool TryBuildModel(BattleCharacterModel model, PocketSlotDescription slot, out IItemActionModel itemActionModel)
		{
			itemActionModel = null;
			return false;
		}

		public bool TryBuildModel(IInventoryModel inventoryModel, InventorySlotDescription slot, bool isTakeOnly, Func<InventoryItemDescription, bool> isItemAllowedFunc, out IItemActionModel itemActionModel)
		{
			itemActionModel = null;
			return false;
		}
	}
}
