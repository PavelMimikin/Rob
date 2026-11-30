using Game.Battle.Trunk;
using Models.Models.BattleCharacter;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory.RestrictedCells
{
	public class TrunkRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
	{
		private TrunkDialogView _trunkUIView;

		public TrunkRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel, TrunkDialogView trunkUIView)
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
