using System.Collections.Generic;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global.Settings;
using Game.Shared.Models;
using UI;
using UnityEngine;

namespace Game.Global.SettingsDialog.Updaters
{
	public class SliderAdditiveSettingUpdater<T> : UpdaterPoolItem, IUpdater
	{
		private SliderView _sliderView;

		private IChangeBufferValue<T> _mainSetting;

		private T _mainValueToInactivateSlider;

		private EqualityComparer<T> _comparer;

		private IUpdater _sliderUpdater;

		private bool? _isInteractable;

		public SliderAdditiveSettingUpdater<T> Init(SliderView sliderView, IChangeBufferValue<T> mainSetting, IChangeBufferValue<float> sliderSetting, Vector2 sliderRange, T mainValueToInactivateSlider, EqualityComparer<T> comparer, GlobalUISoundModel uiSoundModel, UpdaterPool updaterPool, IRegisterDisposable disposable, string format = "0.0", int digits = 1)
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
