using Game.Global.Localization;
using Game.Global.Settings;
using UI;

namespace Game.Global.SettingsDialog.Updaters
{
	public class LocaleSettingUpdater : ButtonStepperSettingUpdater<string>
	{
		public LocaleSettingUpdater Init(StepperView stepper, IChangeBufferValue<string> setting, string[] localeModes, LocaleIdentifiersLocalization localeIdentifiersLocalization)
		{
			return null;
		}

		private static string GetString(int index, string[] localeModes, LocaleIdentifiersLocalization localeIdentifiersLocalization)
		{
			return null;
		}
	}
}
