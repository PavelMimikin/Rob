using Game.Global.StreamerMode;

namespace Game.Global.Settings.StreamerMode
{
	public static class StreamerModeRules
	{
		public static bool ShouldHideRealmMapInfo(GameSettingsModel settings, StreamerModeModel streamerModeModel)
		{
			return false;
		}

		public static IStreamerCaptureBlockClient CreateSoftwareClient(StreamerCaptureBlockMode streamerSoftware)
		{
			return null;
		}
	}
}
