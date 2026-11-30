using Core.Updater;
using GameStates;

namespace Game.Battle.NetStats.ConnectionStats
{
	public class ConnectionStatsUpdater : IUpdater
	{
		private readonly ConnectionStatsModel _model;

		private readonly RoomConnectionInfo _connectionInfo;

		public ConnectionStatsUpdater(ConnectionStatsModel model, RoomConnectionInfo connectionInfo)
		{
		}

		public void Update()
		{
		}

		private ConnectionState GetState()
		{
			return ConnectionState.Disconnected;
		}
	}
}
