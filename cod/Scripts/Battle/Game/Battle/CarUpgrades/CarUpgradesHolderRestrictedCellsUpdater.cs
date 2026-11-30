using Game.Battle.Inventory.RestrictedCells;
using Models.Models.BattleCharacter;
using Models.Models.CarUpgradesHolderModel;
using Models.Models.InventoryItemModel;

namespace Game.Battle.CarUpgrades
{
	public class CarUpgradesHolderRestrictedCellsUpdater : RestrictedCellsModelUpdater
	{
		private CarUpgradesSlotModel _hoodSlotsModel;

		private CarUpgradesHolderTypeDescription _holderType;

		public CarUpgradesHolderRestrictedCellsUpdater Init(BattleCharacterModel battleCharacterModel, CarUpgradesSlotModel hoodSlotsModel, RestrictedCellsModel restrictedCellsModel, CarUpgradesHolderTypeDescription holderType)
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
