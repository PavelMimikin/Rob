using Models.Models.BattleCharacter;
using Models.Models.GatherSettlementCollections;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory.RestrictedCells
{
	public class CollectionTableRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
	{
		private GatherSettlementCollectionsModel _gatherSettlementCollectionsModel;

		public CollectionTableRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel, GatherSettlementCollectionsModel gatherSettlementCollectionsModel)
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
