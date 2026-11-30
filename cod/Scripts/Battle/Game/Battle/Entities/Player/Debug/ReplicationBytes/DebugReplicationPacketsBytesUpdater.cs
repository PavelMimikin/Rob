using ClientCore.ReplicationDebug;
using Core.Updater;

namespace Game.Battle.Entities.Player.Debug.ReplicationBytes
{
	public class DebugReplicationPacketsBytesUpdater : IUpdater
	{
		private readonly float[] _percentiles;

		private readonly DebugBattleReplicationModel _debugBattleReplicationModel;

		private readonly DebugReplicationPacketsBytesView _view;

		public DebugReplicationPacketsBytesUpdater(BattleScreenView battleScreenView, DebugBattleReplicationModel debugBattleReplicationModel)
		{
		}

		public void Update()
		{
		}

		private void PrintResult(ReplicationSequencesModel sequences)
		{
		}
	}
}
