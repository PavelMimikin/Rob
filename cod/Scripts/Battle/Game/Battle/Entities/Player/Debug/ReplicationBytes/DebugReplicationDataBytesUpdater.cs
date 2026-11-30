using ClientCore.ReplicationDebug;
using Core.Updater;

namespace Game.Battle.Entities.Player.Debug.ReplicationBytes
{
	public class DebugReplicationDataBytesUpdater : IUpdater
	{
		private readonly float[] _percentiles;

		private readonly DebugBattleReplicationModel _debugBattleReplicationModel;

		private readonly DebugReplicationDataBytesView _view;

		public DebugReplicationDataBytesUpdater(BattleScreenView battleScreenView, DebugBattleReplicationModel debugBattleReplicationModel)
		{
		}

		public void Update()
		{
		}

		private void PrintResult(ReplicationSequencesModel sequences)
		{
		}

		private int ToBytes(int bits)
		{
			return 0;
		}
	}
}
