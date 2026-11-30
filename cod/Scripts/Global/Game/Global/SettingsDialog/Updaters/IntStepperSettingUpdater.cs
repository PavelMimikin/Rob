using Game.Global.Settings;
using UI;
using UnityEngine.Localization;

namespace Game.Global.SettingsDialog.Updaters
{
	public class IntStepperSettingUpdater : ButtonStepperSettingUpdater<int>
	{
		public IntStepperSettingUpdater Init(StepperView stepperView, IChangeBufferValue<int> setting, LocalizedString[] localizedStrings)
		{
			return null;
		}

		private static string GetString(int index, LocalizedString[] localizedStrings)
		{
			return null;
		}
	}
}
