using Game.Global.PlayerPrefsFile;
using Game.Global.Settings;
using Models.References.Location;

namespace Game.Battle.PopUpPresentationDialog
{
	public static class IntroPresentationRule
	{
		public static bool TryOpenPresentationPopupDialog(PresentedObject presentedObject, PopUpPresentationDialogModel dialogModel, PlayerPrefsModel playerPrefsModel, GameSettingsModel gameSettingsModel)
		{
			return false;
		}

		public static bool TryAddLocationCinematicPlayerPrefs(LocationDescription location, PlayerPrefsModel playerPrefsModel)
		{
			return false;
		}

		public static bool TryAddPlayerPrefs(PresentedObject presentedObject, PlayerPrefsModel playerPrefsModel)
		{
			return false;
		}
	}
}
