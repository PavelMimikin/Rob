using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Global.Settings;
using Game.Shared.Models;
using UI;

namespace Game.Global.SettingsDialog.Updaters
{
	public class ToggleAdditiveSettingUpdater<T> : UpdaterPoolItem, IUpdater
	{
		private IChangeBufferValue<bool> _toggleSetting;

		private T _mainValueToInactivateToggle;

		private bool _toggleInactiveValue;

		private EqualityComparer<T> _comparer;

		private ToggleStateView _toggle;

		private IChangeBufferValue<T> _mainSetting;

		private GlobalUISoundModel _uiSoundModel;

		private bool _toggleValue;

		private T _mainValue;

		public ToggleAdditiveSettingUpdater<T> Init(ToggleStateView toggle, IChangeBufferValue<T> mainSetting, IChangeBufferValue<bool> toggleSetting, T mainValueToInactivateToggle, bool toggleInactiveValue, EqualityComparer<T> comparer, GlobalUISoundModel uiSoundModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateValues()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
