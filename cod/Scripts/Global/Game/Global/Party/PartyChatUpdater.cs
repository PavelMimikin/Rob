using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Chat;
using Game.Global.Chat.BlackList;
using Models.Models.ExpiringResource;
using Network.Connection;

namespace Game.Global.Party
{
	public class PartyChatUpdater : IUpdater
	{
		private readonly PartyModel _partyModel;

		private readonly ChatsModel _chatsModel;

		private readonly ChatSourceSettings _partyChatSettings;

		private readonly INow _now;

		private readonly IRoomConnection _regionUserRoom;

		private readonly ChatLocalization _chatLocalization;

		private readonly SystemChatMessageSource _rulesSource;

		private readonly BlackListModel _blackListModel;

		private readonly BadWordsFilterModel _badWordsFilter;

		private readonly ExpiringResourceModel _chatCooldown;

		private readonly SystemChatMessageSource _systemChat;

		private readonly IUpdater _eventsUpdater;

		private IUpdater _updater;

		private IRegisterDisposable _disposable;

		private bool _wasInParty;

		public PartyChatUpdater(GlobalModel globalModel, IRoomConnection regionUserRoom, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void ResolveInParty()
		{
		}
	}
}
