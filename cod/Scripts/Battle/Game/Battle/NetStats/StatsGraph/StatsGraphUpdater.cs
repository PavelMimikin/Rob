using System.Diagnostics;
using Core;
using Core.Updater;
using Game.Battle.NetStats.ConnectionStats;
using Game.Battle.NetStats.InputsStats;
using Game.Battle.NetStats.InterpolationStats;
using Game.Battle.NetStats.PacketStats;

namespace Game.Battle.NetStats.StatsGraph
{
	public class StatsGraphUpdater : IUpdater
	{
		private readonly InterpolationStatsModel _interpolationStatsModel;

		private readonly InputsStatsModel _inputsStatsModel;

		private readonly PacketStatsModel _packetStatsModel;

		private readonly ConnectionStatsModel _connectionStatsModel;

		private readonly InterpolationStatsGraphView _interpolationStatsGraphView;

		private readonly InputsStatsGraphView _inputsStatsGraphView;

		private readonly PacketStatsGraphView _packetStatsGraphView;

		private readonly ConnectionStatsGraphView _connectionStatsGraphView;

		public StatsGraphUpdater(InterpolationStatsModel interpolationStatsModel, InputsStatsModel inputsStatsModel, PacketStatsModel packetStatsModel, ConnectionStatsModel connectionStatsModel, InterpolationStatsGraphView interpolationStatsGraphView, InputsStatsGraphView inputsStatsGraphView, PacketStatsGraphView packetStatsGraphView, ConnectionStatsGraphView connectionStatsGraphView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		[Conditional("DEVELOP")]
		private void InitPacketStatsGraph(IRegisterDisposable registerDisposable)
		{
		}

		[Conditional("DEVELOP")]
		private void DrawPacketStatsGraph()
		{
		}
	}
}
