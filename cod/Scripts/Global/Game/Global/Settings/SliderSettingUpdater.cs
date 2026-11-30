using Core.Pool;
using Core.Updater;
using Game.Shared.Models;
using UI;
using UnityEngine;

namespace Game.Global.Settings
{
	public class SliderSettingUpdater : UpdaterPoolItem, IUpdater
	{
		private SliderView _slider;

		private IChangeBufferValue<float> _setting;

		private GlobalUISoundModel _uiSoundModel;

		private float _oldValue;

		private float _factor;

		private bool _isTouch;

		public SliderSettingUpdater Init(SliderView slider, IChangeBufferValue<float> setting, Vector2 range, GlobalUISoundModel uiSoundModel, string format = "0.0", int digits = 1)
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
