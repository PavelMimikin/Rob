using Game.Battle.Entities.Player.Camera;
using Game.Battle.Markers.Markers3D.Models;
using Game.Battle.Markers.Markers3D.View;

namespace Game.Battle.Markers.Markers3D.Updaters
{
	public class HoverIconMarker3DUpdater : Marker3DUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleCameraModel _cameraModel;

		private readonly Marker3DHoverIconModel _model;

		private readonly Marker3DViewDescription _viewDescription;

		private readonly IconMarker3DView _view;

		public HoverIconMarker3DUpdater(IBattleEntitiesModel battleEntitiesModel, BattleCameraModel cameraModel, Marker3DHoverIconModel model, IconMarker3DView view, BattleScreenContent screenContent)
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
