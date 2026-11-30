using Models.Models.BattleCharacter;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory.RestrictedCells
{
	public class TradeRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
	{
		public TradeRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel)
		{
			return null;
		}

		protected override bool GetIsActive(IInventoryItemModel itemModel)
		{
			return false;
		}
	}
}
