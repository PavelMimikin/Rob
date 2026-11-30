using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Global.Settings;

namespace Game.Global.SettingsDialog.Updaters
{
	public class ControlBinderInteractableAdditiveSettingUpdater<T> : UpdaterPoolItem, IUpdater
	{
		private ControlActionBinderView _view;

		private IChangeBufferValue<T> _mainSetting;

		private T _mainValueToInactivate;

		private EqualityComparer<T> _comparer;

		private bool? _isInteractable;

		public ControlBinderInteractableAdditiveSettingUpdater<T> Init(ControlActionBinderView view, IChangeBufferValue<T> mainSetting, T mainValueToInactivate, EqualityComparer<T> comparer)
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
