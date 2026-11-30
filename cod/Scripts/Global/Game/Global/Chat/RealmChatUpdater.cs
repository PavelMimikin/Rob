using ClientCore.ApplyDataUpdater;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Chat.BlackList;
using Models.Models.ExpiringResource;
using Models.Models.RegionUserRealm;
using Network.Connection;

namespace Game.Global.Chat
{
	public class RealmChatUpdater : IUpdater
	{
		private readonly RegionUserRealmModel _realm;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly BlackListModel _blackListModel;

		private readonly BadWordsFilterModel _badWordsFilter;

		private readonly ExpiringResourceModel _chatCooldown;

		private readonly SystemChatMessageSource _rulesSource;

		private readonly ChatSourceSettings _realmChatSettings;

		private readonly ChatsModel _chatsModel;

		private readonly IRoomConnection _regionUserRoom;

		private readonly ReceivedRequestsModel _receivedRequestsModel;

		private readonly ChatLocalization _chatLocalization;

		private readonly RealmNamesViewDescription _realmNames;

		private readonly INow _now;

		private readonly IRealmInfoSourceModel _realmInfoSourceModel;

		private readonly ChatAccessRules _accessRules;

		private IUpdater _updater;

		private IRegisterDisposable _disposable;

		private bool _hasRealm;

		private int _realm1stName;

		private int _realm2ndName;

		private bool _isChatInited;

		public RealmChatUpdater(GlobalModel globalModel, IRoomConnection regionUserRoom, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, ReceivedRequestsModel receivedRequestsModel)
		{
		}

		public void Update()
		{
		}

		private void ResolveInited()
		{
		}

		private void ResolveInRealm()
		{
		}
	}
}
