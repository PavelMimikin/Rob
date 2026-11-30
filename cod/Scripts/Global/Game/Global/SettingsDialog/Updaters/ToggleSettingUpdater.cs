using Core.Pool;
using Core.Updater;
using Game.Global.Settings;
using Game.Shared.Models;
using UI;

namespace Game.Global.SettingsDialog.Updaters
{
	public class ToggleSettingUpdater : UpdaterPoolItem, IUpdater
	{
		private IChangeBufferValue<bool> _setting;

		private ToggleStateView _toggle;

		private GlobalUISoundModel _uiSoundModel;

		private bool _value;

		public ToggleSettingUpdater Init(ToggleStateView toggle, IChangeBufferValue<bool> setting, GlobalUISoundModel uiSoundModel)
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
