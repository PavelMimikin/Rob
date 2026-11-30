using ClientCore.Time;
using Core.Updater;
using Game.Battle.Entities.Player.Debug;
using Game.Battle.NetStats;
using Game.Battle.NetStats.PacketStats;
using GameStates;
using Network.Connection;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugNetStatsUpdater : IUpdater
	{
		private readonly DebugNetStatsView _view;

		private readonly DebugNetModel _debugNetModel;

		private readonly TimeModel _time;

		private readonly IRoomConnection _connection;

		private readonly RoomConnectionInfo _connectionInfo;

		private readonly PacketStatsModel _packetStatsModel;

		public DebugNetStatsUpdater(DebugNetStatsView view, BattleModel battleModel, IRoomConnection connection, RoomConnectionInfo connectionInfo)
		{
		}

		public void Update()
		{
		}

		private void CountExtrapolates()
		{
		}

		private void UpdateViewStats()
		{
		}
	}
}
