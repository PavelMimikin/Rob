using Core.Updater;
using Game.Global.Ui;
using UnityEngine;

namespace Game.Battle.Map.MapObjectInfoPanelViews
{
	public class MapObjectInfoPanelPositionUpdater : IUpdater
	{
		private readonly MapDialogView _view;

		private readonly MapDialogModel _model;

		private readonly MapSizeModel _mapSizeModel;

		private readonly RectTransform _infoView;

		private IMapMarkerModel _markerModel;

		private HorizontalAnchor _horizontalAnchor;

		private bool _wasInScreen;

		public MapObjectInfoPanelPositionUpdater(MapDialogModel model, MapSizeModel mapSizeModel, MapDialogView view)
		{
		}

		public void Update()
		{
		}
	}
}
