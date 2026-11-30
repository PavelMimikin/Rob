using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Chat;
using Network.Connection;

namespace Game.Battle.Player
{
	public class BattleChatInputAvailableUpdater : IUpdater
	{
		private readonly ChatChannelModel _chatChannel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IRoomConnection _battleRoom;

		private readonly INow _now;

		private readonly ChatAccessRules _accessRules;

		public BattleChatInputAvailableUpdater(ChatChannelModel chatChannel, IBattleEntitiesModel battleEntitiesModel, IRoomConnection battleRoom, INow now, ChatAccessRules accessRules, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
