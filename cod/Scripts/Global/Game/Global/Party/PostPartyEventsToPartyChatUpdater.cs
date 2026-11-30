using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Chat;

namespace Game.Global.Party
{
	public class PostPartyEventsToPartyChatUpdater : IUpdater
	{
		private struct PartyMember
		{
			public long PublicId;

			public string ClanTag;

			public string Nickname;
		}

		private readonly PartyModel _partyModel;

		private readonly INow _now;

		private readonly ChatLocalization _chatLocalization;

		private readonly SystemChatMessageSource _chatSource;

		private readonly PartyMember[] _oldMembers;

		private bool _wasInParty;

		public PostPartyEventsToPartyChatUpdater(PartyModel partyModel, GlobalScreenContent globalScreenContent, INow now)
		{
		}

		public void Update()
		{
		}

		private void ResolvePartyRoster()
		{
		}

		private void ResolveInParty(out bool isInParty)
		{
			isInParty = default(bool);
		}
	}
}
