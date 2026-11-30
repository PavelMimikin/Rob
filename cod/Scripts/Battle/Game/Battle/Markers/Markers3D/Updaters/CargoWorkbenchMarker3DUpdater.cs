using Framework.Core.Now;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.Markers.Markers3D.Models;
using Game.Battle.Markers.Markers3D.View;

namespace Game.Battle.Markers.Markers3D.Updaters
{
	public class CargoWorkbenchMarker3DUpdater : Marker3DUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleCameraModel _cameraModel;

		private readonly Marker3DCargoWorkbenchModel _model;

		private readonly INow _now;

		private readonly Marker3DViewDescription _viewDescription;

		private readonly CargoWorkbenchMarker3DView _view;

		public CargoWorkbenchMarker3DUpdater(IBattleEntitiesModel battleEntitiesModel, BattleCameraModel cameraModel, Marker3DCargoWorkbenchModel model, CargoWorkbenchMarker3DView view, INow now, BattleScreenContent screenContent)
		{
		}

		protected override void UpdateVisibility(out bool isActuallyVisible)
		{
			isActuallyVisible = default(bool);
		}

		protected override void UpdateData()
		{
		}
	}
}
