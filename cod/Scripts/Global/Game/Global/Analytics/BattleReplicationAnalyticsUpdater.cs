using Analytics.Providers;
using Core.Updater;
using Framework.Core.Now;
using GameStates;
using Models.Models.UserRegion;

namespace Game.Global.Analytics
{
	public class BattleReplicationAnalyticsUpdater : IUpdater
	{
		private const float _millisecondsInSecond = 1000f;

		private readonly IFluentAnalyticsProvider _analyticsProvider;

		private readonly PerformanceMonitoringModel _model;

		private readonly BattleReplicationStatsModel _statsModel;

		private readonly UserRegionModel _userRegionModel;

		private readonly INow _now;

		private readonly RoomConnectionInfo _connectionInfo;

		private bool _isInBattle;

		private bool _wasConnected;

		private long _battleStartTs;

		private string _location;

		private int _startWholes;

		private int _startDataStalls;

		private long _startDataStallsMs;

		public BattleReplicationAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model, BattleReplicationStatsModel statsModel, UserRegionModel userRegionModel, INow now, RoomConnectionInfo connectionInfo)
		{
		}

		public void Update()
		{
		}

		private void UpdateLocation()
		{
		}

		private void UpdateDisconnect(long now)
		{
		}

		private bool IsDisconnectedByNetwork()
		{
			return false;
		}

		private void UpdateBattle(long now)
		{
		}

		private void StartBattle(long now)
		{
		}

		private void SendBattle(long now)
		{
		}

		private void SendDisconnect(long now)
		{
		}
	}
}
