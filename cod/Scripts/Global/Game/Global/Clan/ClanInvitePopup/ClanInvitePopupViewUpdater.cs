using Core.Updater;
using Framework.Core.Now;
using Models.References.Clan;

namespace Game.Global.Clan.ClanInvitePopup
{
	public class ClanInvitePopupViewUpdater : IUpdater
	{
		private readonly ClanInvitePopupView _popupView;

		private readonly ClanInvitePopupModel _popupModel;

		private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions;

		private readonly ISetNow _now;

		private ClanEmblemDescription _emblem;

		public ClanInvitePopupViewUpdater(ClanInvitePopupView popupView, ClanInvitePopupModel popupModel, ClanEmblemViewDescriptions clanEmblemViewDescriptions, ISetNow now)
		{
		}

		public void Update()
		{
		}
	}
}
