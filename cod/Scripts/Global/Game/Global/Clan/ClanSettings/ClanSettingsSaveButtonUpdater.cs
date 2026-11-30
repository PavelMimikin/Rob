using Core.Updater;
using Game.Global.Clan.Model;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsSaveButtonUpdater : IUpdater
	{
		private readonly ClanSettingsDialogModel _dialogModel;

		private readonly ClanModel _clanModel;

		private readonly ClanSettingsDialogView _dialogView;

		private bool _needSave;

		public ClanSettingsSaveButtonUpdater(ClanSettingsDialogModel dialogModel, ClanModel clanModel, ClanSettingsDialogView dialogView, ClanLocalization clanLocalization)
		{
		}

		public void Update()
		{
		}

		private bool GetNeedSave()
		{
			return false;
		}
	}
}
