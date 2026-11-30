using Core.Pool;
using Core.Updater;
using Framework.Core.Collections;
using Game.Shared.Models.Screens;

namespace Game.Battle.Inventory
{
	public class ExternalInventoryCloseOnLostWorldEntityUpdater<T> : UpdaterPoolItem, IUpdater
	{
		private ReadOnly.Dictionary<int, T> _worldEntitiesCollectionModel;

		private IScreenModel _dialogModel;

		private int _entityId;

		public ExternalInventoryCloseOnLostWorldEntityUpdater<T> Init(ReadOnly.Dictionary<int, T> worldEntitiesCollectionModel, IScreenModel dialogModel, int entityId)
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
