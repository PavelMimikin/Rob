using Core.Updater;
using GameStates;
using Models.Data;

namespace Game.Network
{
	public class RegionUserConnectionInfoUpdater : IUpdater
	{
		private readonly RegionConnectionData _data;

		private readonly RoomConnectionInfo _connectionInfo;

		private readonly AuthorizationInfo _authorizationInfo;

		public RegionUserConnectionInfoUpdater(RegionConnectionData data, RoomConnectionInfo connectionInfo, AuthorizationInfo authorizationInfo)
		{
		}

		public void Update()
		{
		}
	}
}
