using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Npc;
using Game.Battle.TargetHint;
using Game.Targets;

namespace Game.Battle.Entities.Building.Updaters
{
	public class NpcTargetHintUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private TargetHintObjectsModel _targetHintObjectsModel;

		private ITargetObject _targetObject;

		private BattleNpcModel _npcModel;

		private bool _isVisible;

		public NpcTargetHintUpdater Init(TargetHintObjectsModel targetHintObjectsModel, ITargetObject targetObject, BattleNpcModel npcModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateVisible(bool isVisible)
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
