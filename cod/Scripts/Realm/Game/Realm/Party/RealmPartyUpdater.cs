using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Party;
using Network.Connections;

namespace Game.Realm.Party
{
	public class RealmPartyUpdater : IUpdater
	{
		private readonly IUpdater _inviteToPartyIntentionUpdater;

		private readonly IUpdater _inviteDeclinedNotificationUpdater;

		private readonly IUpdater _partyPanelUpdater;

		public RealmPartyUpdater(GlobalModel globalModel, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, PartyMemberPanelsView partyView)
		{
		}

		public void Update()
		{
		}
	}
}
