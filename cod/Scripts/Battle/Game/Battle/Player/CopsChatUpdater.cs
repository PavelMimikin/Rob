using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Chat;
using Game.Global.Chat.BlackList;
using Models.Models.BattleData;
using Network.Connection;

namespace Game.Battle.Player
{
	public class CopsChatUpdater : IUpdater
	{
		private readonly IBattleData _battleData;

		private readonly BattleModel _battleModel;

		private readonly ChatSourceSettings _copChatSettings;

		private readonly ChatsModel _chatsModel;

		private readonly IRoomConnection _battleRoom;

		private readonly ChatLocalization _chatLocalization;

		private readonly BlackListModel _blackListModel;

		private readonly BadWordsFilterModel _badWordsFilter;

		private readonly SystemChatMessageSource _systemChat;

		private readonly ChatDialogModel _chatDialog;

		private readonly ChatAccessRules _accessRules;

		private IUpdater _updater;

		private IRegisterDisposable _disposable;

		private bool _wasCop;

		public CopsChatUpdater(IBattleData battleData, BattleModel battleModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, IRoomConnection battleRoom, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void ResolveInChat()
		{
		}
	}
}
