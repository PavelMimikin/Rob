using Core.Pool;
using Core.Updater;
using Models.References.VigilantNpc;

namespace Game.Battle.Entities.Npc.VigilantNpc
{
	public class VigilantNpcAnimatorUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private BattleNpcModel _battleNpc;

		private VigilantNpcView _view;

		private VigilantNpcStateDescription _oldState;

		public VigilantNpcAnimatorUpdater Init(BattleNpcModel battleNpc, VigilantNpcView view)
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
