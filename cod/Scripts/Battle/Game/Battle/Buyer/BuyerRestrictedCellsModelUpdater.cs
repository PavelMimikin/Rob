using System;
using Game.Battle.Inventory;
using Game.Battle.Inventory.RestrictedCells;
using Models.Models.BattleCharacter;
using Models.Models.InventoryItemModel;
using Models.Models.WorldEntities;
using Models.References.Inventory;

namespace Game.Battle.Buyer
{
	public class BuyerRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
	{
		private Func<InventoryItemDescription, bool> _isItemAllowed;

		public BuyerRestrictedCellsModelUpdater Init(WorldEntitiesModel worldEntitiesModel, BattleCharacterModel battleCharacterModel, CurrentInventoryModel buyerInventory, RestrictedCellsModel restrictedCellsModel)
		{
			return null;
		}

		protected override bool GetIsActive(IInventoryItemModel itemModel)
		{
			return false;
		}

		protected override void Dispose()
		{
		}
	}
}
