using Core.Updater;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsIsCreatingUpdater : IUpdater
	{
		private readonly ClanSettingsDialogModel _dialogModel;

		private readonly ClanSettingsDialogView _view;

		private bool _isClanCreating;

		public ClanSettingsIsCreatingUpdater(ClanSettingsDialogModel dialogModel, ClanSettingsDialogView view)
		{
		}

		public void Update()
		{
		}
	}
}
