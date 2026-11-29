using References.Attributes;

namespace Models.References.Replication;

[BinarySerializable]
public class ReplicationGridLayerDescription
{
	public int CellSize { get; }

	public int StartReplicationRadius { get; }

	public int StopReplicationRadius { get; }

	public ReplicationGridLayerDescription(int cellSize, int startReplicationRadius, int stopReplicationRadius)
	{
	}
}
