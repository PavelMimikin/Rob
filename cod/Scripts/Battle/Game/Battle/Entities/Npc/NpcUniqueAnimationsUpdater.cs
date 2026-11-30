using Core.Pool;
using Core.Updater;

namespace Game.Battle.Entities.Npc
{
	public class NpcUniqueAnimationsUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private NpcUniqueAnimatorView _animatorView;

		private float _resetSeriesTime;

		private float _shootActionTime;

		public NpcUniqueAnimationsUpdater Init(NpcUniqueAnimatorView animatorView)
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
