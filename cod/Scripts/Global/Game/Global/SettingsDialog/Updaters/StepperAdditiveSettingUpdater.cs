using System;
using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global.Settings;
using UI;
using UnityEngine.Localization;

namespace Game.Global.SettingsDialog.Updaters
{
	public class StepperAdditiveSettingUpdater<TMain, TSetting> : UpdaterPoolItem, IUpdater where TSetting : Enum
	{
		private StepperView _stepperView;

		private IChangeBufferValue<TMain> _mainSetting;

		private TMain _mainValueToInactivateStepper;

		private EqualityComparer<TMain> _comparer;

		private IUpdater _stepperUpdater;

		private bool? _isInteractable;

		public StepperAdditiveSettingUpdater<TMain, TSetting> Init(StepperView stepperView, IChangeBufferValue<TMain> mainSetting, IChangeBufferValue<TSetting> stepperSetting, TMain mainValueToInactivateStepper, EqualityComparer<TMain> comparer, LocalizedString[] localizedStrings, UpdaterPool updaterPool, IRegisterDisposable disposable, bool inverse = false)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private bool UpdateInteractable()
		{
			return false;
		}

		void IUpdater.Update()
		{
		}
	}
}
