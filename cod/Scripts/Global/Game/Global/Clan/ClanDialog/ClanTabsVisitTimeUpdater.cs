using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.PlayerPrefsFile;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanTabsVisitTimeUpdater : IUpdater
	{
		private readonly ClanDialogModel _dialogModel;

		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly INow _now;

		private ClanTabs? _tab;

		private ClanMembersTabs? _membersTab;

		public ClanTabsVisitTimeUpdater(ClanDialogModel dialogModel, PlayerPrefsModel playerPrefsModel, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateTimestamps(ClanTabs currentTab, ClanMembersTabs currentMembersTab)
		{
		}

		private void TryUpdateRequestsClickTs()
		{
		}

		private void TryUpdateRequestsClickTs(ClanTabs currentTab, ClanMembersTabs currentMembersTab)
		{
		}

		private void TryUpdateAppointmentsClickTs(ClanTabs currentTab)
		{
		}

		private void TryUpdateProtectionClickTs(ClanTabs currentTab)
		{
		}
	}
}
