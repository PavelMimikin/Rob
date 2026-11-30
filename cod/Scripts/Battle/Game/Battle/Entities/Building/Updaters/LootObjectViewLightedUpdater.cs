using Core.Pool;
using Core.Updater;
using Game.Locations;
using Models.Models.LootObjectModel;

namespace Game.Battle.Entities.Building.Updaters
{
	public class LootObjectViewLightedUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private LightedView _view;

		private ILootObjectModel _lootObjectModel;

		private bool _isTaken;

		public LootObjectViewLightedUpdater Init(ILootObjectModel lootObjectModel, LightedView view)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		public void Stop()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
