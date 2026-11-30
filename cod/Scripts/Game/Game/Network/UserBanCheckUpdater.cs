using Core.Updater;
using Framework.Core.Now;
using Game.Global.UserInited;
using Game.Start;
using GameStates;
using Models.Data;
using Network.Config;

namespace Game.Network
{
	public class UserBanCheckUpdater : IUpdater
	{
		private readonly UserClientData _userData;

		private readonly GameErrorHandler _gameErrorHandler;

		private readonly RoomConnectionInfo _userConnectionInfo;

		private readonly InitedModel _userInitedModel;

		private readonly ISetNow _userNow;

		private readonly GameConfig _gameConfig;

		public UserBanCheckUpdater(GameModel model, UserClientData userData, GameErrorHandler gameErrorHandler, GameConfig gameConfig)
		{
		}

		public void Update()
		{
		}
	}
}
