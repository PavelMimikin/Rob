using Core.Pool;
using Core.Updater;
using Models.References;

namespace Game.Battle.Markers.ObserverPingMarker
{
	public class CameraPingMarkerUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private IBattleEntitiesModel _battleEntitiesModel;

		private PingMarkerCollidersModel _pingMarkerCollidersModel;

		private CameraEntityView _cameraEntityView;

		private PingMarkTypeDescription _result;

		public CameraPingMarkerUpdater Init(IBattleEntitiesModel battleEntitiesModel, PingMarkerCollidersModel pingMarkerCollidersModel, CameraEntityView cameraEntityView)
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

		private void DisposePingMarker()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
