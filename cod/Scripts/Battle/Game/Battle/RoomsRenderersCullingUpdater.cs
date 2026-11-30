using System.Collections.Generic;
using Core.Updater;
using Game.Battle.Entities.Player.Camera;
using Utils.RenderersCullingSystem;

namespace Game.Battle
{
	public class RoomsRenderersCullingUpdater : IUpdater
	{
		private readonly RenderersCullingRoomsViewModel _roomsViewModel;

		private readonly BattleCameraModel _cameraModel;

		private readonly RoomsRenderersCuller _roomsRenderersCuller;

		public RoomsRenderersCullingUpdater(RenderersCullingRoomsViewModel roomsViewModel, List<RenderersCullingRoomModel> rooms, RenderersVisibility visibility, BattleCameraModel cameraModel)
		{
		}

		public void Update()
		{
		}
	}
}
