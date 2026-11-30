using Core.Pool;
using Core.Updater;

namespace Game.Battle.Entities.Npc.VigilantNpc
{
	public class VigilantNpcsColliderDeadUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private BattleNpcModel _battleNpcModel;

		private NpcView _npcView;

		public VigilantNpcsColliderDeadUpdater Init(BattleNpcModel battleNpcModel, NpcView npcView)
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
