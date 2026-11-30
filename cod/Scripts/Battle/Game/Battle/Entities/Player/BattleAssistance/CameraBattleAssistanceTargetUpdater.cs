using Core.Pool;
using Core.Updater;
using Models.Models.Camera;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class CameraBattleAssistanceTargetUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private IBattleEntitiesModel _battleEntitiesModel;

		private BattleAssistanceModel _battleAssistanceModel;

		private CameraModel _model;

		private CameraEntityView _view;

		private bool _isActive;

		public CameraBattleAssistanceTargetUpdater Init(BattleModel battleModel, CameraModel model, CameraEntityView view)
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
