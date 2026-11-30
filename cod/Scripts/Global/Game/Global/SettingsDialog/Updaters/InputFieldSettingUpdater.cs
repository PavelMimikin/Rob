using Core.Pool;
using Core.Updater;
using Game.Global.Settings;
using UI;

namespace Game.Global.SettingsDialog.Updaters
{
	public class InputFieldSettingUpdater : UpdaterPoolItem, IUpdater
	{
		private IChangeBufferValue<string> _setting;

		private InputFieldView _inputField;

		private string _value;

		public InputFieldSettingUpdater Init(InputFieldView inputField, IChangeBufferValue<string> setting)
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
