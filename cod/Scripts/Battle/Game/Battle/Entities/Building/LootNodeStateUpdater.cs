using Core.Pool;
using Core.Updater;
using Game.Locations;
using Models.Models.LootNode;

namespace Game.Battle.Entities.Building
{
	public class LootNodeStateUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private LootNodeView _view;

		private LootNodeModel _lootNode;

		private int _small;

		private int _half;

		public LootNodeStateUpdater Init(LootNodeView view, LootNodeModel lootNode)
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

		private LootNodeState GetState()
		{
			return LootNodeState.Empty;
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
