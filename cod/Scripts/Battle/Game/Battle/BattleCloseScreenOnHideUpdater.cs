using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Models.Models.BattleCharacterStateModel;

namespace Game.Battle
{
	public class BattleCloseScreenOnHideUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryDialogModel _inventoryDialogModel;

		private IBattleEntitiesModel _battleEntitiesModel;

		private BattleCharacterState _state;

		public BattleCloseScreenOnHideUpdater Init(InventoryDialogModel inventoryDialogModel, IBattleEntitiesModel battleEntitiesModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
