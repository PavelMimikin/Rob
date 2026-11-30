using Core.Updater;
using Game.Global.Settings;
using Game.Shared.Models;
using UI;

namespace Game.Global.Checkbox
{
	public class CheckboxSettingUpdater : IUpdater
	{
		private readonly IChangeBufferValue<bool> _setting;

		private readonly ToggleStateView _toggleView;

		private readonly GlobalUISoundModel _uiSoundModel;

		private bool _value;

		public CheckboxSettingUpdater(ToggleStateView toggleView, IChangeBufferValue<bool> setting, GlobalUISoundModel uiSoundModel)
		{
		}

		public void Update()
		{
		}
	}
}
