using Core.Pool;
using Core.Updater;
using Game.Locations;
using Utils.RenderersCullingSystem;

namespace Game.Battle.Entities.Building.Updaters
{
	public class RoomCullingViewUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private IRoomCulledView _view;

		private RenderersCullingRoomModel _roomModel;

		private bool _isCulled;

		public RoomCullingViewUpdater Init(IRoomCulledView view, RenderersCullingRoomModel roomModel)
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
