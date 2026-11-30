using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Chat;
using Game.Global.Chat.BlackList;
using Game.Global.Clan.Model;
using Models.Models.ExpiringResource;
using Network.Connection;

namespace Game.Global.Clan
{
	public class ClanChatUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly ChatsModel _chatsModel;

		private readonly ChatSourceSettings _clanChatSettings;

		private readonly INow _now;

		private readonly IRoomConnection _regionUserRoom;

		private readonly ChatLocalization _chatLocalization;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BlackListModel _blackListModel;

		private readonly BadWordsFilterModel _badWordsFilter;

		private readonly SystemChatMessageSource _systemChat;

		private readonly SystemChatMessageSource _clanBattleChat;

		private readonly ExpiringResourceModel _chatCooldown;

		private IUpdater _updater;

		private IRegisterDisposable _disposable;

		private bool _wasInClan;

		public ClanChatUpdater(GlobalModel globalModel, IRoomConnection regionUserRoom, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void ResolveInClan()
		{
		}
	}
}
