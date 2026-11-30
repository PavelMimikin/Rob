using Core.Updater;
using UI;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsPageArrowUpdater : IUpdater
	{
		private readonly ClanSettingsDialogModel _dialogModel;

		private readonly CompositeButtonView _pageButton;

		private readonly int _inactivePage;

		private bool _wasInteractable;

		public ClanSettingsPageArrowUpdater(ClanSettingsDialogModel dialogModel, CompositeButtonView pageButton, int inactivePage)
		{
		}

		public void Update()
		{
		}
	}
}
