using Core.Updater;
using Framework.Core.Now;
using Game.Global.Clan.Model;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanAppointmentsNotificationUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly ClanDialogModel _dialogModel;

		private readonly INow _now;

		private readonly TabView<ClanTabs> _tabView;

		private bool _isVisible;

		public ClanAppointmentsNotificationUpdater(ClanModel clanModel, ClanDialogModel dialogModel, INow now, TabView<ClanTabs> tabView)
		{
		}

		public void Update()
		{
		}

		private bool GetIsActive(long now)
		{
			return false;
		}
	}
}
