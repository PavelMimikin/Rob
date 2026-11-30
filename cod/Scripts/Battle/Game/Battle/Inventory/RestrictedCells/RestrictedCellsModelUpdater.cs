using Core.Pool;
using Core.Updater;
using Models.Models.BattleCharacter;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Inventory.RestrictedCells
{
	public abstract class RestrictedCellsModelUpdater : UpdaterPoolItem, IUpdater
	{
		private BattleCharacterModel _battleCharacterModel;

		private RestrictedCellsModel _restrictedCellsModel;

		protected void InitBase(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel)
		{
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected abstract bool GetIsActive(IInventoryItemModel itemModel);

		void IUpdater.Update()
		{
		}
	}
}
