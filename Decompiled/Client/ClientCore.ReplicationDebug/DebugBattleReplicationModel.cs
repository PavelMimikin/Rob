namespace ClientCore.ReplicationDebug;

public class DebugBattleReplicationModel
{
	public bool IsDataDebugEnabled { get; set; }

	public ReplicationSequencesModel DataSequences { get; }

	public bool IsPacketsDebugEnabled { get; set; }

	public ReplicationSequencesModel PacketsSequences { get; }

	public DebugBattleReplicationModel(bool isDataDebugEnabled = false, bool isPacketsDebugEnabled = false)
	{
	}
}
