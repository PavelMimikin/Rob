using Game.Global.SettingsDialog.Updaters;
using UI;
using UnityEngine.Localization;

namespace Game.Global.Settings
{
	public class AntiAliasingSettingUpdater : ButtonStepperSettingUpdater<AntialiasingDescription>
	{
		public AntiAliasingSettingUpdater Init(StepperView stepper, IChangeBufferValue<AntialiasingDescription> setting, LocalizedString disabledText)
		{
			return null;
		}

		private static string GetString(int index, LocalizedString disabledText)
		{
			return null;
		}
	}
}
