using Core.Updater;
using Game.Battle.Ui;
using Game.Global.Settings;
using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class PerformanceInfoViewUpdater : IUpdater
	{
		private const int _updatesPerSecond = 4;

		private readonly GameSettingsModel _gameSettingModel;

		private readonly NetworkConnectionStatusModel _networkModel;

		private readonly PerformanceInfoView _view;

		private float _deltaTimeSum;

		private int _frameCount;

		private bool? _isFpsEnabled;

		private bool? _isPingEnabled;

		private bool? _isPacketsEnabled;

		public PerformanceInfoViewUpdater(GameSettingsModel gameSettingModel, NetworkConnectionStatusModel networkModel, PerformanceInfoView view)
		{
		}

		public void Update()
		{
		}

		private void UpdateVisibility()
		{
		}

		private void SetVisibility(ref bool? value, bool newValue, GameObject panel)
		{
		}

		private void UpdateFps()
		{
		}

		private void UpdateNetwork()
		{
		}
	}
}
