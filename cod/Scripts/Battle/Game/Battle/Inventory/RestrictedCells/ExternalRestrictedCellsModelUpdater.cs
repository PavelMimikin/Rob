using System;
using Models.Models.BattleCharacter;
using Models.Models.InventoryItemModel;
using Models.Models.WorldEntities;
using Models.References.Inventory;

namespace Game.Battle.Inventory.RestrictedCells
{
	public class ExternalRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
	{
		private WorldEntitiesModel _worldEntitiesModel;

		private CurrentInventoryModel _currentInventoryModel;

		private Func<InventoryItemDescription, bool> _isItemAllowed;

		public ExternalRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, WorldEntitiesModel worldEntitiesModel, RestrictedCellsModel restrictedCellsModel, CurrentInventoryModel currentInventoryModel)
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
