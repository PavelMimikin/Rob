using System;
using Models.Inventory.ItemActionModel;
using Models.Models.BattleCharacter;
using Models.Models.InventoryModel;
using Models.References.Inventory;

namespace Models.Inventory.ItemActionModels
{
	public interface IItemActionModels
	{
		bool TryBuildModel(BattleCharacterModel model, InventorySlotDescription slot, out IItemActionModel itemActionModel);

		bool TryBuildModel(BattleCharacterModel model, EquipSlotDescription slot, out IItemActionModel itemActionModel);

		bool TryBuildModel(BattleCharacterModel model, PocketSlotDescription slot, out IItemActionModel itemActionModel);

		bool TryBuildModel(IInventoryModel inventoryModel, InventorySlotDescription slot, bool isTakeOnly, Func<InventoryItemDescription, bool> isItemAllowedFunc, out IItemActionModel itemActionModel);
	}
}
