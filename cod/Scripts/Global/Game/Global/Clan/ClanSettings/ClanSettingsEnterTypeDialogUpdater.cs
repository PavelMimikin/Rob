using Core.Updater;
using Game.Common;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsEnterTypeDialogUpdater : IUpdater
	{
		private readonly ClanSettingsDialogModel _dialogModel;

		private readonly ClanSettingsDialogView _dialogView;

		private int _wasEnterTypeIndex;

		public ClanSettingsEnterTypeDialogUpdater(ClanSettingsDialogModel dialogModel, ClanSettingsDialogView dialogView, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
