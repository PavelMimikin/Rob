using System;
using Models.Models.BattleCharacter;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory.RestrictedCells
{
	public class VehicleRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
	{
		private Func<IInventoryItemModel, bool> _isValidItem;

		public VehicleRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel, Func<IInventoryItemModel, bool> isValidItem)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override bool GetIsActive(IInventoryItemModel itemModel)
		{
			return false;
		}
	}
}
