using Models.Models.BattleCharacter;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory.RestrictedCells
{
	public class MoneyLaunderingRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
	{
		public MoneyLaunderingRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel)
		{
			return null;
		}

		protected override bool GetIsActive(IInventoryItemModel itemModel)
		{
			return false;
		}
	}
}
