using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Global.Settings;
using UI;
using UnityEngine.Localization;

namespace Game.Global.SettingsDialog.Updaters
{
	public class SoundDevicesStepperUpdater : UpdaterPoolItem, IUpdater
	{
		private StepperView _stepperView;

		private GameSetting _gameSettings;

		private IChangeBufferValue<string> _deviceSetting;

		private List<string> _devices;

		private LocalizedString _defaultDeviceLocalizedString;

		private int _devicesCount;

		private int _currentIndex;

		public SoundDevicesStepperUpdater Init(StepperView stepperView, GameSetting gameSettings, IChangeBufferValue<string> deviceSetting, List<string> devices, LocalizedString defaultDeviceLocalizedString)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private string GetDeviceName(string deviceKey)
		{
			return null;
		}

		void IUpdater.Update()
		{
		}
	}
}
