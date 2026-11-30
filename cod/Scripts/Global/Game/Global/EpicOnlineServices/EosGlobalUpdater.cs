using Core.Updater;
using Epic.OnlineServices.Utils;
using GameStates;
using Network.Connection;

namespace Game.Global.EpicOnlineServices
{
	public class EosGlobalUpdater : IUpdater
	{
		private readonly IUpdater[] _updaters;

		public EosGlobalUpdater(GlobalModel globalModel, RoomConnectionInfo regionUserConnectionInfo, IRoomConnection regionUserRoomConnection, IEosAuthorizer eosAuthorizer)
		{
		}

		public void Update()
		{
		}
	}
}
