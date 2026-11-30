using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global.Settings;
using UI;
using UnityEngine.Localization;

namespace Game.Global.SettingsDialog.Updaters
{
	public class SoundDevicesAdditiveStepperUpdater<T> : UpdaterPoolItem, IUpdater
	{
		private StepperView _stepperView;

		private IChangeBufferValue<T> _mainSetting;

		private T _mainValueToInactivateStepper;

		private EqualityComparer<T> _comparer;

		private IUpdater _stepperUpdater;

		private bool? _isInteractable;

		public SoundDevicesAdditiveStepperUpdater<T> Init(StepperView stepperView, GameSetting gameSettings, IChangeBufferValue<string> deviceSetting, List<string> devices, LocalizedString defaultDeviceLocalizedString, IChangeBufferValue<T> mainSetting, T mainValueToInactivateStepper, EqualityComparer<T> comparer, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
