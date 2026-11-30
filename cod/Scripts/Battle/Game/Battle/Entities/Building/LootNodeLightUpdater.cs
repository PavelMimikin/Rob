using Core.Pool;
using Core.Updater;
using Game.Locations;
using Models.Models.LootNode;

namespace Game.Battle.Entities.Building
{
	public class LootNodeLightUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private LootNodeModel _lootNodeModel;

		private LightedView _lightedView;

		private bool _isEmpty;

		public LootNodeLightUpdater Init(LootNodeModel lootNodeModel, LightedView lightedView)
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
