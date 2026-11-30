using Game.Global.Settings;
using Game.Global.StreamerMode;

namespace Game.Realm.StreamerMode
{
	public static class RealmStreamerModeRules
	{
		public static bool ShouldHideRealmSelectionInfo(GameSettingsModel settings, StreamerModeModel streamerModeModel, RealmModel realmModel)
		{
			return false;
		}
	}
}
