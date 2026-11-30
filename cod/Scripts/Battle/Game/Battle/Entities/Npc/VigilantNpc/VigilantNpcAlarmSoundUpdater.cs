using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.VigilantNPC;
using JetBrains.Annotations;
using Models.References.VigilantNpc;

namespace Game.Battle.Entities.Npc.VigilantNpc
{
	public class VigilantNpcAlarmSoundUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private BattleNpcModel _battleNpc;

		private VigilantNpcView _view;

		private NpcViewDescriptions _npcViewDescriptions;

		[CanBeNull]
		private VigilantNpcStateDescription _currentState;

		public VigilantNpcAlarmSoundUpdater Init(BattleNpcModel battleNpc, VigilantNpcView view, NpcViewDescriptions npcViewDescriptions)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void StopSounds()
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
