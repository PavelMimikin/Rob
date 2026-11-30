using System;
using Game.Global.SettingsDialog.Updaters;
using UI;
using UnityEngine.Localization;

namespace Game.Global.Settings
{
	public class StepperSettingUpdater<T> : ButtonStepperSettingUpdater<T> where T : Enum
	{
		public StepperSettingUpdater<T> Init(StepperView stepperView, IChangeBufferValue<T> setting, LocalizedString[] localizedStrings, bool inverse = false)
		{
			return null;
		}

		public StepperSettingUpdater<T> Init(StepperView stepperView, IChangeBufferValue<T> setting, LocalizedString[] localizedStrings, T[] values, bool inverse = false)
		{
			return null;
		}

		private static string GetString(int index, LocalizedString[] localizedStrings)
		{
			return null;
		}
	}
}
