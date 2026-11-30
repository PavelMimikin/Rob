using Core.Pool;
using Core.Updater;
using Game.Shared.Models.Screens;

namespace Game.Battle.Inventory
{
	public class ExternalInventoryCloseOnLostBattleEntityUpdater : UpdaterPoolItem, IUpdater
	{
		private IBattleEntitiesModel _battleEntitiesModel;

		private IScreenModel _dialogModel;

		private int _entityId;

		public ExternalInventoryCloseOnLostBattleEntityUpdater Init(IBattleEntitiesModel battleEntitiesModel, IScreenModel dialogModel, int entityId)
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
