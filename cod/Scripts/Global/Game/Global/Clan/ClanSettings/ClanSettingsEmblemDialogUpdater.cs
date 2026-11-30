using Core.Updater;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsEmblemDialogUpdater : IUpdater
	{
		private readonly ClanSettingsDialogModel _dialogModel;

		private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions;

		private readonly ClanEmblemView _emblemView;

		private int _emblemIndex;

		public ClanSettingsEmblemDialogUpdater(ClanSettingsDialogModel dialogModel, ClanEmblemViewDescriptions clanEmblemViewDescriptions, ClanEmblemView emblemView)
		{
		}

		public void Update()
		{
		}
	}
}
