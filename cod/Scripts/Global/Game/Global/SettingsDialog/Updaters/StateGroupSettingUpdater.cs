using System;
using Core.Pool;
using Core.Updater;
using Game.Global.Settings;
using Utils.UiState;

namespace Game.Global.SettingsDialog.Updaters
{
	public class StateGroupSettingUpdater<T> : UpdaterPoolItem, IUpdater where T : Enum
	{
		private StateGroup _stateGroup;

		private IChangeBufferValue<T> _setting;

		public StateGroupSettingUpdater<T> Init(StateGroup stateGroup, IChangeBufferValue<T> setting)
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
