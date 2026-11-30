using Game.Battle.Entities.Player.Camera;
using Game.Battle.Markers.Markers3D.Models;
using Game.Battle.Markers.Markers3D.View;
using Game.Global.Party;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Updaters
{
	public class VehicleMarker3DUpdater : Marker3DUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleCameraModel _cameraModel;

		private readonly Marker3DVehicleModel _model;

		private readonly Marker3DViewDescription _viewDescription;

		private readonly ColorPartyViewDescription _colorPartyViewDescription;

		private readonly VehicleMarker3DView _view;

		private Color _color;

		public VehicleMarker3DUpdater(IBattleEntitiesModel battleEntitiesModel, BattleCameraModel cameraModel, Marker3DVehicleModel model, VehicleMarker3DView view, BattleScreenContent screenContent)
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
