using Core.Updater;
using Game.Global.Settings;
using Game.Global.UI.Map;
using UnityEngine;

namespace Game.Battle.Map.MapObjectInfoPanelViews
{
	public class MapZoomOnTapMissUpdater : IUpdater
	{
		private readonly InputActions _inputActions;

		private readonly MapDialogModel _dialogModel;

		private readonly InBattleSettingsModel _settingsModel;

		private readonly MapView _mapView;

		private readonly RectTransform _view;

		public MapZoomOnTapMissUpdater(InputActions inputActions, MapDialogModel dialogModel, InBattleSettingsModel settingsModel, MapObjectInfoPanelView view, MapView mapView)
		{
		}

		public void Update()
		{
		}
	}
}
