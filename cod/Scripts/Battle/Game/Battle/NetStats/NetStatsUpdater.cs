using System.Text;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.NetStats.RateValue;
using Network.Connection;

namespace Game.Battle.NetStats
{
	public class NetStatsUpdater : IUpdater
	{
		private const string _percent = "%";

		private const string _ms = "ms";

		private readonly NetStatsView _view;

		private readonly TimeModel _time;

		private readonly IRoomConnection _connection;

		private readonly Game.Battle.NetStats.RateValue.RateValue _extrapolateCount;

		private readonly StringBuilder _valuesStringBuilder;

		private string _tickIndexRollback;

		public NetStatsUpdater(NetStatsView view, BattleModel battleModel, IRoomConnection connection)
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
