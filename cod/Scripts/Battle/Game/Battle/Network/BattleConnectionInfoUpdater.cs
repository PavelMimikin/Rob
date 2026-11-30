using Core.Updater;
using GameStates;
using Models.Models.BattleConnection;
using Models.Models.RegionUserBattleRoom;

namespace Game.Battle.Network
{
	public class BattleConnectionInfoUpdater : IUpdater
	{
		private readonly RegionUserBattleRoomModel _battleRoomModel;

		private readonly BattleConnectionModel _battleConnectionModel;

		private readonly RoomConnectionInfo _connectionInfo;

		private readonly AuthorizationInfo _authorizationInfo;

		private byte[] _sessionGuid;

		public BattleConnectionInfoUpdater(ConnectionState connectionState, RegionUserBattleRoomModel battleRoomModel)
		{
		}

		public void Update()
		{
		}

		private bool SequenceEqual(byte[] array1, byte[] array2)
		{
			return false;
		}
	}
}
