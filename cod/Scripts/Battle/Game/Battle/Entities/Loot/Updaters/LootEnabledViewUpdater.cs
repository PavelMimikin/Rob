using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Loot;

namespace Game.Battle.Entities.Loot.Updaters
{
	public class LootEnabledViewUpdater : UpdaterPoolItem, IUpdater
	{
		private LootEntityView _view;

		private EntityDataStateModel _dataState;

		public LootEnabledViewUpdater Init(LootEntityView view, EntityDataStateModel dataState)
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
