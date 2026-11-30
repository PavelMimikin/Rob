using Core.Updater;
using Framework.Core.Now;
using Game.Global.Clan.Model;

namespace Game.Global.Clan.ClanInvitePopup
{
	public class ClanInvitePopupCloseUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly ClanInvitePopupModel _popupModel;

		private readonly INow _now;

		public ClanInvitePopupCloseUpdater(ClanModel clanModel, ClanInvitePopupModel popupModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
