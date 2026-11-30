using Inputs;

namespace Game.Global.Settings
{
	public static class SettingBuffersFactory
	{
		private class SetDeterministicValueOnChange<TValue>
		{
			private readonly IChangeBufferValue<TValue> _bufferToSet;

			private readonly TValue _valueToSet;

			public SetDeterministicValueOnChange(IChangeBufferValue<TValue> bufferToSet, TValue valueToSet)
			{
			}

			public void Set<TAny>(TAny _)
			{
			}
		}

		public static GameSettingsModel Build(SettingsModel settingsModel, SettingsPreset graphicsPreset, AdvancedGameSettings advancedGameSettings, DeviceId deviceModelCurrentDeviceId, out bool needToResetToDefault)
		{
			needToResetToDefault = default(bool);
			return null;
		}

		private static void SetGraphicsQuality(SettingsQualityDescription quality, GameSettingsModel buffers, SettingsPreset presets)
		{
		}
	}
}
