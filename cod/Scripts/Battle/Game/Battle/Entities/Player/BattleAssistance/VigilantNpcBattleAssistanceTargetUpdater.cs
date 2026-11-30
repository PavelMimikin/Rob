using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Npc;
using Game.Battle.Entities.Npc.VigilantNpc;
using Game.Global;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class VigilantNpcBattleAssistanceTargetUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private GlobalModel _globalModel;

		private IBattleEntitiesModel _battleEntitiesModel;

		private BattleAssistanceModel _battleAssistanceModel;

		private BattleNpcModel _battleNpc;

		private VigilantNpcView _view;

		private bool _isActive;

		public VigilantNpcBattleAssistanceTargetUpdater Init(GlobalModel globalModel, BattleModel battleModel, BattleNpcModel battleNpc, VigilantNpcView view)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateActive(bool isActive)
		{
		}

		public void Stop()
		{
		}

		private bool IsActive()
		{
			return false;
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
