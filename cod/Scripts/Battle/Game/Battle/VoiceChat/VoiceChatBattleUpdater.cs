using Core;
using Core.Updater;
using Epic.OnlineServices;
using Framework.Core.Now;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Common;
using Game.Global;
using GameStates;
using Network.Connection;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly IRoomConnection _battleRoomConnection;

		private readonly RoomConnectionInfo _battleConnectionInfo;

		private readonly INow _now;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly NotificationKeys _notificationKeys;

		private readonly IUpdater _logUpdater;

		private IRegisterDisposable _registerDisposable;

		private IUpdater[] _updaters;

		private bool _canUpdate;

		private ProductUserId _roomCachedProductUserId;

		public VoiceChatBattleUpdater(GlobalModel globalModel, BattleModel battleModel, IRoomConnection battleRoomConnection, RoomConnectionInfo battleConnectionInfo, INow now, GlobalScreenContent globalScreenContent, NotificationKeys notificationKeys, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
