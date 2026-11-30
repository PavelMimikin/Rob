using Content.ContentWrappers;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Player.Camera;

namespace Game.Battle.Ui.HUD.Compass
{
	public class CompassViewUpdater : IUpdater
	{
		private readonly PooledLoadedComponentContent<CompassMarkerView> _signalMarkerContent;

		private readonly PooledLoadedComponentContent<CompassMarkerView> _teammateMarkerContent;

		private readonly IUpdater _updaters;

		public CompassViewUpdater(CompassMarkersModel markersModel, BattleCameraModel cameraModel, CompassView view, BattleScreenContent battleScreenContent, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
