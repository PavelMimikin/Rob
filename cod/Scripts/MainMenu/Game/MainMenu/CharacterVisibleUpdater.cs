using Core.Updater;
using Game.Global;
using Game.Global.SettingsDialog;
using Game.Global.UI.SkinCenter;
using UnityEngine;

namespace Game.MainMenu
{
	public class CharacterVisibleUpdater : IUpdater
	{
		private readonly GameObject _characterPlaceholder;

		private readonly MainMenuModel _mainMenuModel;

		private readonly SkinCenterDialogModel _skinCenterDialogModel;

		private readonly SettingsDialogModel _settingsDialogModel;

		public CharacterVisibleUpdater(GlobalModel globalModel, MainMenuModel mainMenuModel, GameObject characterPlaceholder)
		{
		}

		public void Update()
		{
		}

		private bool IsDialogActive()
		{
			return false;
		}
	}
}
