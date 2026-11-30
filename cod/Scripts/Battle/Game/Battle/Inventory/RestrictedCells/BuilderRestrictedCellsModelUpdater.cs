using Game.Battle.Builder;
using Models.Models.BattleCharacter;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory.RestrictedCells
{
	public class BuilderRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
	{
		private BuilderSlotsModel _slotsModel;

		public BuilderRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel, BuilderSlotsModel slotsModel)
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
