using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Game.Global.Settings;
using UI;
using UnityEngine.Localization;

namespace Game.Global.SettingsDialog.Updaters
{
	public class StepperDescriptionSettingUpdater<T> : ButtonStepperSettingUpdater<T> where T : class, IEnumItem
	{
		public StepperDescriptionSettingUpdater<T> Init(StepperView stepperView, IChangeBufferValue<T> setting, ReadOnlyEnum<T> @enum, LocalizedString[] localizedStrings, bool inverse = false)
		{
			return null;
		}

		public StepperDescriptionSettingUpdater<T> Init(StepperView stepperView, IChangeBufferValue<T> setting, LocalizedString[] localizedStrings, T[] values, bool inverse = false)
		{
			return null;
		}

		private static string GetString(int index, LocalizedString[] localizedStrings)
		{
			return null;
		}
	}
}
