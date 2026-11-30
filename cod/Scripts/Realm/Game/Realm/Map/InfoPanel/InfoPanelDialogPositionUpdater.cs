using Core.Updater;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Global.Ui;
using Game.Realm.Map.InfoPanel.Model;
using Game.Realm.Map.Selection;
using Game.Realm.Sectors;
using UnityEngine;

namespace Game.Realm.Map.InfoPanel
{
	public class InfoPanelDialogPositionUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmGridView _gridView;

		private readonly Camera _camera;

		private readonly RectTransform _view;

		private readonly InfoPanelDialogModel _model;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private RealmSelection _selection;

		private HorizontalAnchor _horizontalAnchor;

		private bool _wasInScreen;

		public InfoPanelDialogPositionUpdater(RealmModel realmModel, RealmInfoPanelDialogView view, RealmGridView gridView, Camera camera, GameSettingsModel gameSettings, StreamerModeModel streamerModeModel)
		{
		}

		public void Update()
		{
		}
	}
}
